using VPet.Plugin.GoldenBoost.Domain;
using Xunit;

namespace VPet.Plugin.GoldenBoost.Tests;

public class LevelMathTests
{
    [Theory]
    [InlineData(1, 1, 99)]
    [InlineData(1, 2, 399)]
    [InlineData(5, 5, 899)]
    public void MaxExpValueBelowCeiling_MatchesNativeThresholds(int level, int ceiling, double expected)
    {
        Assert.Equal(expected, LevelMath.MaxExpValueBelowCeiling(level, ceiling));
    }

    [Theory]
    [InlineData(1, 0.0, 50)]
    [InlineData(1, 0.0, 2_000)]
    [InlineData(950, 120.0, 1_200)]
    [InlineData(37, 5.5, 100_000)]
    public void MaxSafeExpGrant_IsTightUpperBoundWithoutBreakthroughs(int level, double exp, int ceiling)
    {
        long grant = LevelMath.MaxSafeExpGrant(level, exp, ceiling);

        var atLimit = new NativeSave { Level = level, LevelMax = int.MaxValue / 200 };
        atLimit.Exp = exp + grant;
        Assert.True(atLimit.Level <= ceiling);

        var overLimit = new NativeSave { Level = level, LevelMax = int.MaxValue / 200 };
        overLimit.Exp = exp + grant + 2;
        Assert.Equal(ceiling + 1, overLimit.Level);
    }

    [Fact]
    public void MaxSafeExpGrant_NeverLetsNativeLevelPassCeiling_WithBreakthroughs()
    {
        var random = new Random(1234);
        for (int i = 0; i < 300; i++)
        {
            int levelMax = random.Next(0, 50);
            int level = random.Next(Math.Max(1, 100 * levelMax), 1000 + 100 * levelMax);
            double exp = random.Next(0, 200 * level - 100);
            int ceiling = level + random.Next(0, 5_000);

            var save = new NativeSave { Level = level, LevelMax = levelMax };
            save.Exp = exp;
            save.Exp += LevelMath.MaxSafeExpGrant(level, exp, ceiling);

            Assert.InRange(save.Level, 1, ceiling);
        }
    }

    [Fact]
    public void MaxSafeExpGrant_AtProductionCeiling_KeepsNativeIntMathSafe()
    {
        long grant = LevelMath.MaxSafeExpGrant(1, 0, RewardLimits.LevelCeiling);
        var save = new NativeSave();
        save.Exp += grant;

        Assert.True(save.Level <= RewardLimits.LevelCeiling);
        Assert.True(save.LevelUpNeed() > 0);
        Assert.True((long)save.Level * 50 < int.MaxValue);
    }

    [Fact]
    public void MaxSafeExpGrant_IsZeroAtOrAboveCeiling()
    {
        Assert.Equal(0, LevelMath.MaxSafeExpGrant(10, 0, 10));
        Assert.Equal(0, LevelMath.MaxSafeExpGrant(11, 0, 10));
    }

    [Theory]
    [InlineData(0.0, 1_000, 1_000)]
    [InlineData(999.5, 1_000, 0)]
    [InlineData(1_500.0, 1_000, 0)]
    [InlineData(-1e18, 1_000, 1_000)]
    public void MaxSafeMoneyGrant_RespectsCeiling(double money, long ceiling, long expected)
    {
        Assert.Equal(expected, LevelMath.MaxSafeMoneyGrant(money, ceiling));
    }

    [Fact]
    public void SaturatingAdd_DoesNotWrap()
    {
        Assert.Equal(long.MaxValue, LevelMath.SaturatingAdd(long.MaxValue - 1, 5));
        Assert.Equal(7, LevelMath.SaturatingAdd(3, 4));
    }
}
