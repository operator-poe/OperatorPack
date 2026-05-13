using ExileCore.Shared.Attributes;
using ExileCore.Shared.Interfaces;
using ExileCore.Shared.Nodes;
using System.Windows.Forms;

namespace OperatorPack;

public sealed class OperatorPackSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new(true);

    [Menu("Show Status Window", "Displays a tiny sanity-check window for the plugin shell.")]
    public ToggleNode ShowStatusWindow { get; set; } = new(false);

    [Menu("Toggle Status Window Hotkey")]
    public HotkeyNodeV2 ToggleStatusWindowHotkey { get; set; } = new(Keys.None);
}
