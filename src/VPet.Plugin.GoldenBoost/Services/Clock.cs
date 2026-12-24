using System;
using System.Globalization;

namespace VPet.Plugin.GoldenBoost.Services;

public interface IClock
{
    DateTime UtcNow { get; }

    /// <summary>The player's local calendar day, used for the daily claim limit.</summary>
    string Today { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;

    public string Today => DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
