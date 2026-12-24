namespace VPet.Plugin.GoldenBoost.Repositories;

/// <summary>A flat string map, backed in game by one LinePutScript line.</summary>
public interface IKeyValueStore
{
    string? Get(string key);

    void Set(string key, string value);
}
