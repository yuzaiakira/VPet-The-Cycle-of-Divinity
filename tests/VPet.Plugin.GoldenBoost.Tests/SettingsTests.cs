using VPet.Plugin.GoldenBoost.Domain;
using VPet.Plugin.GoldenBoost.Repositories;
using VPet.Plugin.GoldenBoost.Tasks;
using Xunit;

namespace VPet.Plugin.GoldenBoost.Tests;

public class SettingsTests
{
    [Theory]
    [InlineData("1000", 1_000)]
    [InlineData("1_000_000", 1_000_000)]
    [InlineData("1,000,000", 1_000_000)]
    [InlineData("2.5m", 2_500_000)]
    [InlineData("1T", 1_000_000_000_000)]
    [InlineData("0", 0)]
    public void ParseAmount_AcceptsReadableNumbers(string text, long expected)
    {
        Assert.Equal(expected, SettingsCodec.ParseAmount(text));
    }

    [Theory]
    [InlineData("-5")]
    [InlineData("abc")]
    [InlineData("1.5")]
    [InlineData("")]
    [InlineData("NaN")]
    [InlineData("1e9")]
    public void ParseAmount_RejectsInvalidNumbers(string text)
    {
        Assert.Throws<FormatException>(() => SettingsCodec.ParseAmount(text));
    }

    [Fact]
    public void ParseAmount_RejectsOverflow()
    {
        Assert.Throws<OverflowException>(() => SettingsCodec.ParseAmount("99999999999999999999t"));
    }

    [Fact]
    public void FormatThenParse_RoundTrips()
    {
        var settings = new RewardSettings(123, 456, 7, 8, false);
        var parsed = SettingsCodec.Build(SettingsCodec.ParseText(SettingsCodec.Format(settings)), RewardSettings.Default);
        Assert.Equal(settings, parsed);
    }

    [Theory]
    [InlineData("bogus = 1")]
    [InlineData("xp = 1\nxp = 2")]
    [InlineData("just text")]
    public void ParseText_RejectsMalformedInput(string text)
    {
        Assert.Throws<FormatException>(() => SettingsCodec.ParseText(text));
    }

    [Fact]
    public void Validate_RejectsOutOfRangeAndAllZero()
    {
        Assert.Throws<SettingsValidationException>(() => SettingsValidator.Validate(RewardSettings.Default with { ExpPerClaim = RewardLimits.MaxExpPerClaim + 1 }));
        Assert.Throws<SettingsValidationException>(() => SettingsValidator.Validate(RewardSettings.Default with { CooldownSeconds = -1 }));
        Assert.Throws<SettingsValidationException>(() => SettingsValidator.Validate(RewardSettings.Default with { ExpPerClaim = 0, MoneyPerClaim = 0 }));
    }

    [Fact]
    public void UpdateSettingsTask_SavesValidEdits_AndKeepsUnmentionedKeys()
    {
        var store = new DictionaryStore();
        var task = new UpdateSettingsTask(new SettingsRepository(store));

        var result = task.Execute("# comment\nxp = 5m\ndaily_limit: 10");

        Assert.True(result.Success);
        Assert.Equal("5000000", store.Values[SettingKey.Exp]);
        Assert.Equal("10", store.Values[SettingKey.DailyLimit]);
        Assert.Equal(RewardLimits.DefaultMoneyPerClaim.ToString(), store.Values[SettingKey.Money]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("xp = lots")]
    [InlineData("xp = 2t")]
    [InlineData("xp = 0\nmoney = 0")]
    public void UpdateSettingsTask_RejectsInvalidEdits_WithoutWriting(string text)
    {
        var store = new DictionaryStore();
        var result = new UpdateSettingsTask(new SettingsRepository(store)).Execute(text);

        Assert.False(result.Success);
        Assert.Equal(ErrorCode.ValidationFailed, result.Code);
        Assert.Empty(store.Values);
    }

    [Fact]
    public void LedgerRepository_RoundTrips_AndToleratesGarbage()
    {
        var store = new DictionaryStore();
        var repository = new ClaimLedgerRepository(store);
        var ledger = new ClaimLedger(3, new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc), "2026-01-02", 2, 99, 77);

        repository.Save(ledger);
        Assert.Equal(ledger, repository.Load("2026-01-02"));

        store.Values[LedgerKey.TotalClaims] = "not a number";
        store.Values[LedgerKey.LastClaimUtcTicks] = "-5";
        var recovered = repository.Load("2026-01-02");
        Assert.Equal(0, recovered.TotalClaims);
        Assert.Null(recovered.LastClaimUtc);
    }
}
