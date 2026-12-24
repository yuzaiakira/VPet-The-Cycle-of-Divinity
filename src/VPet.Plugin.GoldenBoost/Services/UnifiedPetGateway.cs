using VPet_Simulator.Unified.Interface;

namespace VPet.Plugin.GoldenBoost.Services;

/// <summary>Maps <see cref="IPetGateway"/> onto the cross-platform <see cref="IPetHost"/> contract.</summary>
public sealed class UnifiedPetGateway(IPetHost host) : IPetGateway
{
    public int Level => host.Save.Level;

    public double Exp => host.Save.Exp;

    public double Money => host.Save.Money;

    public bool HashCheck => host.HashCheck;

    public void DisableHashCheck() => host.HashCheckOff();

    public void AddExp(long amount)
    {
        IPetSave save = host.Save;
        save.Exp += amount;
    }

    public void AddMoney(long amount)
    {
        IPetSave save = host.Save;
        save.Money += amount;
    }

    public void SaveGame() => host.SaveGame();

    public void Log(string message) => host.Log(message);
}
