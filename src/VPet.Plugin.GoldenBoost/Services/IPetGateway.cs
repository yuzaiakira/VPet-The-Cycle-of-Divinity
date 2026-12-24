namespace VPet.Plugin.GoldenBoost.Services;

/// <summary>The slice of the game the reward pipeline touches.</summary>
public interface IPetGateway
{
    int Level { get; }

    double Exp { get; }

    double Money { get; }

    /// <summary>True while the save is still eligible for the game's anti-cheat verification.</summary>
    bool HashCheck { get; }

    /// <summary>Marks the save as modified. The official mod rules require this before a cheat takes effect.</summary>
    void DisableHashCheck();

    /// <summary>Adds experience through the native setter, which runs the game's own level-up logic.</summary>
    void AddExp(long amount);

    void AddMoney(long amount);

    void SaveGame();

    void Log(string message);
}
