# Agent Instructions

## C# Standards

### Never use `dynamic`

Do NOT use `dynamic` as a variable type, parameter type, return type, or field type. ExileCore's API is fully statically typed. Use concrete ExileCore types (`Element`, `Entity`, `Inventory`, `NormalInventoryItem`, etc.).

### Prefer `var` for locals, explicit types for signatures

Use `var` when the type is obvious from the right-hand side. Always use explicit types in method parameters, return types, and fields.

### Null-conditional chains

When accessing deep property chains, dereference once into a local variable rather than repeating the chain in multiple places.

### ImGui / overlay conventions

- Overlay classes implement `IOverlayRenderer` (`ShouldRender` + `Render`).
- Keep `Render()` as a thin dispatcher that delegates to focused helper methods.
- Use `TimeCache<T>` for expensive computed draw data; rebuild through a private `BuildCache()` method.

## ExileCore Reload / Lifetime Safety

ExileCore hot reload can leave old plugin wrappers, debug rows, coroutines, worker jobs, or loaded assemblies alive. Treat reload cleanup as part of every feature that starts work or stores static state.

- Keep `OnPluginDestroyForHotReload`, `OnClose`, and `OnUnload` wired to one idempotent cleanup method.
- After cleanup, stale instances should become inert: `Tick()`, `Render()`, entity hooks, and area hooks should return immediately.
- Use the AppDomain generation token (`<PluginName>.ActiveInstanceToken`) to detect replacement. New instances claim it in `Initialise()`; old instances check it at the top of hot paths and self-clean if another instance has replaced them.
- Track every `OnValueChanged +=` or other event subscription with a matching `-=` action. Do not subscribe anonymous lambdas unless you store the delegate for cleanup.
- Avoid cached static copies of plugin instances. Use a property or pass dependencies explicitly.
- Avoid fire-and-forget `Task.Run`, raw `Thread`, timers, `TcpListener`, `FileSystemWatcher`, and long-lived cancellation sources unless they are tracked and stopped/disposed during cleanup.
- For plugin-owned coroutines, stop them explicitly on cleanup. Be cautious with `CoroutinePriority.Critical`; host `Done()` paths may not stop critical coroutines.
- Release external controllers/resources explicitly (sockets, sound players, unmanaged handles, input controllers, etc.).
- If using ExileCore debug/performance data, remember `DebugInformation` rows are real objects in `Core.DebugInformations`; remove this plugin's stale `[P]`, `[R]`, and `[A]` rows on reload. Debug rows alone are mostly display/history, but stale wrappers/coroutines/threads behind them can keep doing real CPU work.
- Do not rely on plugin-side cleanup to fix host reload bugs globally. Plugin cleanup can make this plugin inert and cheaper, but ExileCore may still keep host-owned wrappers or assemblies until the process exits.
- If duplicate debug rows or CPU use remain after plugin cleanup, assume the host still owns stale wrappers/jobs. The practical clean workaround is a full `Loader.exe` restart before rebuilding/copying the plugin DLL.
- Prefer graceful loader restart automation: call `CloseMainWindow()`, wait for exit, then use `Stop-Process` only as a fallback before building and restarting `Loader.exe`.

## ExileCore Type Reference

ExileCore is closed-source in this workspace. A generated type snapshot should live at `docs/exilecore_types.json`. Use targeted searches for specific types/properties instead of reading the whole file.
