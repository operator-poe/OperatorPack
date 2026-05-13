using ExileCore;
using ExileCore.Shared;
using ExileCore.Shared.Nodes;
using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OperatorPack;

public sealed class OperatorPack : BaseSettingsPlugin<OperatorPackSettings>
{
    private const string PluginId = "OperatorPack";

    internal static OperatorPack Instance { get; private set; }

    private readonly ReloadSafety _reloadSafety = new(PluginId);
    private readonly List<Action> _cleanupActions = new();
    private ItemOverlay.OverlayManager _overlayManager;

    public override bool Initialise()
    {
        _reloadSafety.ClaimCurrentInstance();
        Instance = this;
        PruneStalePluginDebugInformation();

        _overlayManager = new ItemOverlay.OverlayManager();
        _overlayManager.Register(new ItemOverlay.StatusOverlay(this));

        RegisterHotkey(Settings.ToggleStatusWindowHotkey);

        return base.Initialise();
    }

    public override void OnPluginDestroyForHotReload()
    {
        CleanupPluginLifetime(stopSharedWork: true);
        RemoveCurrentPluginDebugInformation();
        base.OnPluginDestroyForHotReload();
    }

    public override void OnClose()
    {
        CleanupPluginLifetime(stopSharedWork: true);
        base.OnClose();
    }

    public override void OnUnload()
    {
        CleanupPluginLifetime(stopSharedWork: true);
        base.OnUnload();
    }

    public override Job Tick()
    {
        if (ShouldCeaseOperation())
            return null;

        if (Settings.ToggleStatusWindowHotkey.PressedOnce())
            Settings.ShowStatusWindow.Value = !Settings.ShowStatusWindow.Value;

        return null;
    }

    public override void Render()
    {
        if (ShouldCeaseOperation())
            return;

        _overlayManager.RenderAll();
    }

    public override void AreaChange(AreaInstance area)
    {
        if (ShouldCeaseOperation())
            return;
    }

    private bool ShouldCeaseOperation()
    {
        if (_reloadSafety.CleanupStarted)
            return true;

        if (_reloadSafety.IsCurrentInstance())
            return false;

        CleanupPluginLifetime(stopSharedWork: false);
        RemoveCurrentPluginDebugInformation();
        return true;
    }

    private void CleanupPluginLifetime(bool stopSharedWork)
    {
        if (!_reloadSafety.TryBeginCleanup())
            return;

        foreach (var cleanupAction in _cleanupActions)
            CleanupStep(cleanupAction, "run registered cleanup action");

        _cleanupActions.Clear();

        if (stopSharedWork)
            CleanupStep(StopKnownCoroutines, "stop known coroutines");

        _reloadSafety.ClearCurrentTokenIfOwned();

        if (ReferenceEquals(Instance, this))
            Instance = null;
    }

    private void RegisterHotkey(HotkeyNodeV2 hotkey)
    {
        Input.RegisterKey(hotkey.Value);
        Action handler = () => Input.RegisterKey(hotkey.Value);
        hotkey.OnValueChanged += handler;
        _cleanupActions.Add(() => hotkey.OnValueChanged -= handler);
    }

    private static void CleanupStep(Action action, string description)
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            DebugWindow.LogError($"OperatorPack cleanup failed to {description}: {e.Message}");
        }
    }

    private static void StopKnownCoroutines()
    {
        StopCoroutineByName("OperatorPack_Main");
    }

    private static void StopCoroutineByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return;

        try
        {
            var coroutine = Core.ParallelRunner.FindByName(name) ?? Core.MainRunner.FindByName(name);
            if (coroutine != null && !coroutine.IsDone)
                coroutine.Done(true);
        }
        catch (Exception e)
        {
            DebugWindow.LogError($"OperatorPack failed to stop coroutine {name}: {e.Message}");
        }
    }

    private void PruneStalePluginDebugInformation()
    {
        var currentRows = GetCurrentPluginDebugInformation().ToHashSet();
        var names = GetPluginDebugRowNames();

        lock (Core.SyncLocker)
        {
            for (var i = Core.DebugInformations.Count - 1; i >= 0; i--)
            {
                var debugInformation = Core.DebugInformations[i];
                if (names.Contains(debugInformation.Name) && !currentRows.Contains(debugInformation))
                    Core.DebugInformations.RemoveAt(i);
            }
        }
    }

    private void RemoveCurrentPluginDebugInformation()
    {
        var currentRows = GetCurrentPluginDebugInformation().ToHashSet();
        if (currentRows.Count == 0)
            return;

        lock (Core.SyncLocker)
        {
            for (var i = Core.DebugInformations.Count - 1; i >= 0; i--)
            {
                if (currentRows.Contains(Core.DebugInformations[i]))
                    Core.DebugInformations.RemoveAt(i);
            }
        }
    }

    private IEnumerable<DebugInformation> GetCurrentPluginDebugInformation()
    {
        var wrappers = PluginManager?.Plugins;
        if (wrappers == null)
            yield break;

        foreach (var wrapper in wrappers)
        {
            if (!ReferenceEquals(wrapper.Plugin, this))
                continue;

            if (wrapper.TickDebugInformation != null)
                yield return wrapper.TickDebugInformation;
            if (wrapper.RenderDebugInformation != null)
                yield return wrapper.RenderDebugInformation;
            if (wrapper.AreaChangeDebugInformation != null)
                yield return wrapper.AreaChangeDebugInformation;
        }
    }

    private HashSet<string> GetPluginDebugRowNames()
    {
        return new HashSet<string>
        {
            $"{Name} [P]",
            $"{Name} [R]",
            $"{Name} [A]",
        };
    }
}
