using System;
using System.Threading;

namespace VPet.Plugin.GoldenBoost.Services;

/// <summary>Lets exactly one claim run at a time, even if the menu fires twice or a dialog callback re-enters.</summary>
public sealed class ClaimGate
{
    private int busy;

    /// <summary>Returns a lease that must be disposed, or null if another claim is still running.</summary>
    public IDisposable? TryEnter() =>
        Interlocked.CompareExchange(ref busy, 1, 0) == 0 ? new Lease(this) : null;

    private sealed class Lease(ClaimGate gate) : IDisposable
    {
        private int disposed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref disposed, 1) == 0)
                Volatile.Write(ref gate.busy, 0);
        }
    }
}
