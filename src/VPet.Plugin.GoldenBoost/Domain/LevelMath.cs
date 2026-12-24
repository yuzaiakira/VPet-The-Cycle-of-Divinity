using System;

namespace VPet.Plugin.GoldenBoost.Domain;

/// <summary>
/// Mirrors the level-up rule of the game's <c>GameSave_VPet.Exp</c> setter:
/// each level from <c>L</c> to <c>L+1</c> costs <c>200 * L - 100</c> experience, and passing
/// <c>1000 + 100 * LevelMax</c> moves the pet to the next breakthrough tier at a lower level.
/// </summary>
public static class LevelMath
{
    /// <summary>
    /// Largest experience value the native setter can receive without the level exceeding <paramref name="ceiling"/>.
    /// Breakthroughs only ever lower the level, so ignoring them gives a safe upper bound.
    /// </summary>
    public static double MaxExpValueBelowCeiling(int level, int ceiling)
    {
        double levelsToOverflow = (double)ceiling + 1 - level;
        return 100.0 * levelsToOverflow * ((double)level + ceiling - 1) - 1;
    }

    /// <summary>Largest whole experience grant that keeps the level at or below <paramref name="ceiling"/>.</summary>
    public static long MaxSafeExpGrant(int level, double currentExp, int ceiling)
    {
        double headroom = Math.Floor(MaxExpValueBelowCeiling(level, ceiling) - currentExp);
        return headroom <= 0 || level >= ceiling ? 0 : (long)Math.Min(headroom, long.MaxValue / 2);
    }

    /// <summary>Largest whole money grant that keeps the balance at or below <paramref name="ceiling"/>.</summary>
    public static long MaxSafeMoneyGrant(double currentMoney, long ceiling)
    {
        double headroom = Math.Floor(ceiling - currentMoney);
        return headroom <= 0 ? 0 : (long)Math.Min(headroom, ceiling);
    }

    public static long SaturatingAdd(long a, long b)
    {
        long sum = unchecked(a + b);
        return ((a ^ sum) & (b ^ sum)) < 0 ? (a < 0 ? long.MinValue : long.MaxValue) : sum;
    }
}
