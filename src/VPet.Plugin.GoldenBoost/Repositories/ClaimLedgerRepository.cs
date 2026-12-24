using System;
using System.Globalization;

namespace VPet.Plugin.GoldenBoost.Repositories;

/// <summary>
/// Persists the claim history inside the current save's custom data, so it is written
/// in the same save file, at the same moment, as the money and experience it describes.
/// </summary>
public sealed class ClaimLedgerRepository(IKeyValueStore store)
{
    /// <summary>Loads the ledger. Unreadable fields fall back to zero rather than blocking the player.</summary>
    public ClaimLedger Load(string today)
    {
        long ticks = ReadLong(LedgerKey.LastClaimUtcTicks);
        DateTime? lastClaim = ticks > DateTime.MinValue.Ticks && ticks < DateTime.MaxValue.Ticks
            ? new DateTime(ticks, DateTimeKind.Utc)
            : null;

        return new ClaimLedger(
            Math.Max(0, ReadLong(LedgerKey.TotalClaims)),
            lastClaim,
            store.Get(LedgerKey.Day) ?? today,
            (int)Math.Clamp(ReadLong(LedgerKey.DayClaims), 0, int.MaxValue),
            Math.Max(0, ReadLong(LedgerKey.TotalExp)),
            Math.Max(0, ReadLong(LedgerKey.TotalMoney)));
    }

    public void Save(ClaimLedger ledger)
    {
        store.Set(LedgerKey.TotalClaims, ledger.TotalClaims.ToString(CultureInfo.InvariantCulture));
        store.Set(LedgerKey.LastClaimUtcTicks, (ledger.LastClaimUtc?.Ticks ?? 0).ToString(CultureInfo.InvariantCulture));
        store.Set(LedgerKey.Day, ledger.Day);
        store.Set(LedgerKey.DayClaims, ledger.DayClaims.ToString(CultureInfo.InvariantCulture));
        store.Set(LedgerKey.TotalExp, ledger.TotalExp.ToString(CultureInfo.InvariantCulture));
        store.Set(LedgerKey.TotalMoney, ledger.TotalMoney.ToString(CultureInfo.InvariantCulture));
    }

    private long ReadLong(string key) =>
        long.TryParse(store.Get(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out long value) ? value : 0;
}
