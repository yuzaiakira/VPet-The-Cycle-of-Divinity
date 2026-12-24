using System;
using LinePutScript;

namespace VPet.Plugin.GoldenBoost.Repositories;

/// <summary>
/// Reads and writes subs of a LinePutScript line resolved on every call, so a save switch or
/// a reloaded Setting.lps is always picked up. Writing a sub that already exists only changes
/// its value, which keeps concurrent auto-saves from observing a resized collection.
/// </summary>
public sealed class LineKeyValueStore(Func<ILine?> find, Func<ILine> findOrAdd) : IKeyValueStore
{
    public string? Get(string key) => find()?.GetString(key);

    public void Set(string key, string value) => findOrAdd().SetString(key, value);
}
