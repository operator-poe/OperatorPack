# OperatorPack

Fresh ExileCore plugin shell with reload-safety defaults.

## Build

Use the default VS Code build task (`Ctrl+Shift+B`) to run:

1. `stop-loader`
2. `build-dotnet`
3. `start-loader`

This avoids ExileCore hot-reload accumulating stale plugin wrappers or worker jobs during development.

## Structure

- `OperatorPack.cs` - main plugin entry point and lifecycle cleanup.
- `OperatorPackSettings.cs` - settings nodes.
- `ReloadSafety.cs` - AppDomain generation token guard for stale instances.
- `ItemOverlay/` - small overlay dispatcher pattern.
- `docs/` - notes and ExileCore type snapshot.
- `.cursor/rules/` and `AGENTS.md` - persistent agent guidance.

## Reload Notes

Plugin-side cleanup can stop plugin-owned work and make stale instances inert, but it cannot fully fix host-owned reload leaks. If duplicate debug rows or idle CPU survive reload, restart `Loader.exe` before rebuilding.
