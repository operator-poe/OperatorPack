using ImGuiNET;

namespace OperatorPack.ItemOverlay;

internal sealed class StatusOverlay : IOverlayRenderer
{
    private readonly OperatorPack _plugin;

    public StatusOverlay(OperatorPack plugin)
    {
        _plugin = plugin;
    }

    public bool ShouldRender()
    {
        return _plugin.Settings.Enable && _plugin.Settings.ShowStatusWindow;
    }

    public void Render()
    {
        var show = _plugin.Settings.ShowStatusWindow.Value;
        ImGui.SetNextWindowSize(new System.Numerics.Vector2(280, 90), ImGuiCond.FirstUseEver);
        if (ImGui.Begin("OperatorPack", ref show))
        {
            ImGui.TextUnformatted("OperatorPack is loaded.");
            ImGui.TextUnformatted("Add feature-specific modules from here.");
        }

        _plugin.Settings.ShowStatusWindow.Value = show;
        ImGui.End();
    }
}
