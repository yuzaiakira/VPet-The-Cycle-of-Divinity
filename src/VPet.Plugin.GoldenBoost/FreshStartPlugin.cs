using System.Reflection;
using VPet_Simulator.Unified.Interface;

namespace VPet.Plugin.GoldenBoost;

/// <summary>
/// Watches item use and, after confirmation, returns the pet to level 1.
/// </summary>
public sealed class FreshStartPlugin : UnifiedPlugin
{
    public const string ItemName = "The Last Wish";

    private object? mainWindow;
    private Delegate? takeItemHandler;

    public FreshStartPlugin(IPetHost host) : base(host)
    {
    }

    public override string PluginName => "GoldenBoost";

    public override void LoadPlugin()
    {
        try
        {
            mainWindow = FindMainWindow();
            if (mainWindow is null)
            {
                Host.Log("The Last Wish could not find the game window.");
                return;
            }

            EventInfo? takeItem = mainWindow.GetType().GetEvent("Event_TakeItem");
            if (takeItem?.EventHandlerType is null)
            {
                Host.Log("The Last Wish could not watch item use.");
                return;
            }

            takeItemHandler = CreateTakeItemHandler(takeItem.EventHandlerType);
            takeItem.AddEventHandler(mainWindow, takeItemHandler);
            Host.Log("The Last Wish is ready.");
        }
        catch (Exception ex)
        {
            Host.Log("The Last Wish failed to start: " + ex);
        }
    }

    public override void EndGame()
    {
        if (mainWindow is not null && takeItemHandler is not null)
            mainWindow.GetType().GetEvent("Event_TakeItem")?.RemoveEventHandler(mainWindow, takeItemHandler);
        takeItemHandler = null;
        mainWindow = null;
    }

    private Delegate CreateTakeItemHandler(Type handlerType)
    {
        Type foodType = handlerType.GenericTypeArguments[0];
        MethodInfo method = typeof(FreshStartPlugin).GetMethod(nameof(OnTakeItem), BindingFlags.Instance | BindingFlags.NonPublic)!
            .MakeGenericMethod(foodType);
        return method.CreateDelegate(handlerType, this);
    }

    private void OnTakeItem<TFood>(TFood food)
    {
        string? name = food?.GetType().GetProperty("Name")?.GetValue(food) as string;
        if (!string.Equals(name, ItemName, StringComparison.Ordinal))
            return;

        Host.RunOnUI(ResetNow);
    }

    private void ResetNow()
    {
        if (!TryResetLevel())
        {
            Host.Log("The Last Wish level reset failed.");
            Host.ShowMessage(Host.Translate("Level reset failed."), Host.Translate("The Last Wish"));
            return;
        }

        Host.Log("The Last Wish returned the pet to level 1.");
        Host.ShowMessage(Host.Translate("The pet is level 1 again."), Host.Translate("The Last Wish"));
    }

    private bool TryResetLevel()
    {
        object? save = ReadSave();
        if (save is null)
            return false;

        Host.HashCheckOff();
        if (!Set(save, "LevelMax", 0) || !Set(save, "Level", 1) || !Set(save, "Exp", 0d) || !Set(save, "LikabilityMax", 100d))
            return false;

        Clamp(save, "Likability", ReadDouble(save, "LikabilityMax"));
        Clamp(save, "Strength", ReadDouble(save, "StrengthMax"));
        Clamp(save, "StrengthFood", ReadDouble(save, "StrengthMax"));
        Clamp(save, "StrengthDrink", ReadDouble(save, "StrengthMax"));
        Clamp(save, "Feeling", ReadDouble(save, "FeelingMax"));
        Host.SaveGame();
        return ReadInt(save, "Level") == 1 && ReadDouble(save, "Exp") == 0d;
    }

    private object? FindMainWindow()
    {
        MethodInfo? getService = Host.GetType().GetMethod("GetService");
        if (getService is null)
            return null;

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (string typeName in new[] { "VPet_Simulator.MutiPlatform.MainWindow", "VPet_Simulator.Windows.MainWindow" })
            {
                Type? windowType = assembly.GetType(typeName);
                if (windowType is null)
                    continue;
                object? window = getService.MakeGenericMethod(windowType).Invoke(Host, null);
                if (window is not null)
                    return window;
            }
        }

        return null;
    }

    private object? ReadSave()
    {
        if (mainWindow is null)
            return null;
        object? core = mainWindow.GetType().GetProperty("Core")?.GetValue(mainWindow);
        return core?.GetType().GetField("Save")?.GetValue(core)
            ?? core?.GetType().GetProperty("Save")?.GetValue(core);
    }

    private static bool Set(object target, string name, object value)
    {
        PropertyInfo? property = target.GetType().GetProperty(name);
        if (property is null || !property.CanWrite)
            return false;
        property.SetValue(target, Convert.ChangeType(value, property.PropertyType));
        return true;
    }

    private static void Clamp(object target, string name, double max)
    {
        PropertyInfo? property = target.GetType().GetProperty(name);
        if (property is null || !property.CanWrite)
            return;
        double current = Convert.ToDouble(property.GetValue(target));
        if (current > max)
            property.SetValue(target, Convert.ChangeType(max, property.PropertyType));
    }

    private static int ReadInt(object target, string name) =>
        Convert.ToInt32(target.GetType().GetProperty(name)?.GetValue(target));

    private static double ReadDouble(object target, string name) =>
        Convert.ToDouble(target.GetType().GetProperty(name)?.GetValue(target));
}
