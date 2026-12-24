using VPet.Plugin.GoldenBoost.Repositories;
using VPet.Plugin.GoldenBoost.Services;

namespace VPet.Plugin.GoldenBoost.Tests;

/// <summary>Reproduces the level-up rule of the game's GameSave_VPet.Exp setter (VPet 1.10.85).</summary>
public sealed class NativeSave
{
    private double exp;

    public int Level { get; set; } = 1;

    public int LevelMax { get; set; }

    public double LikabilityMax { get; set; } = 100;

    public double Money { get; set; }

    public int LevelUpEvents { get; private set; }

    public Action? OnLevelUp { get; set; }

    public int LevelUpNeed() => checked(200 * Level - 100);

    public double Exp
    {
        get => exp;
        set
        {
            int need = LevelUpNeed();
            bool leveled = false;
            while (value >= need)
            {
                leveled = true;
                value -= need;
                LikabilityMax += 10.0;
                if (++Level > 1000 + LevelMax * 100)
                {
                    LevelMax++;
                    Level = 100 * LevelMax;
                }
                need = LevelUpNeed();
            }
            exp = value;
            if (leveled)
            {
                LevelUpEvents++;
                OnLevelUp?.Invoke();
            }
        }
    }
}

public sealed class FakePet : IPetGateway
{
    public NativeSave Save { get; } = new();

    public bool HashCheck { get; set; } = true;

    public int HashCheckOffCalls { get; private set; }

    public int SaveCalls { get; private set; }

    public bool FailSave { get; set; }

    public List<string> Logs { get; } = [];

    public int Level => Save.Level;

    public double Exp => Save.Exp;

    public double Money => Save.Money;

    public void DisableHashCheck()
    {
        HashCheckOffCalls++;
        HashCheck = false;
    }

    public void AddExp(long amount) => Save.Exp += amount;

    public void AddMoney(long amount) => Save.Money += amount;

    public void SaveGame()
    {
        SaveCalls++;
        if (FailSave)
            throw new IOException("disk full");
    }

    public void Log(string message) => Logs.Add(message);
}

public sealed class DictionaryStore : IKeyValueStore
{
    public Dictionary<string, string> Values { get; } = [];

    public string? Get(string key) => Values.TryGetValue(key, out string? value) ? value : null;

    public void Set(string key, string value) => Values[key] = value;
}

public sealed class FakeClock : IClock
{
    public DateTime UtcNow { get; set; } = new(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc);

    public string Today { get; set; } = "2026-12-25";
}
