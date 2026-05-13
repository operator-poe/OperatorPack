# Reload And Lifetime Notes

These notes capture the reload lessons that should stay generic for future ExileCore plugins.

## What The Template Defends Against

- Old plugin instances continuing to receive `Tick`, `Render`, or area hooks after a rebuild.
- Settings/event subscriptions accumulating across reloads.
- Plugin-owned coroutines, background jobs, sockets, timers, or controllers surviving cleanup.
- Stale plugin debug rows cluttering ExileCore's debug window.
- Host-side reload behavior keeping wrappers or assemblies alive even after good plugin cleanup.

## Development Workflow

Use `.vscode/tasks.json` as the default build path. The task gracefully closes `Loader.exe`, force-kills only if needed, builds the plugin, then starts the loader again.

This is heavier than ExileCore hot reload, but it provides the cleanest state while developing features that may create long-lived resources.

## Feature Checklist

- Add every event unsubscription to `_cleanupActions`.
- Track every background task, thread, timer, socket, watcher, and cancellation source.
- Give every plugin-owned coroutine a stable name and stop it from cleanup.
- Put `ShouldCeaseOperation()` at the top of every hot path.
- Never cache a plugin instance in a static field unless the field is cleared during cleanup.
- Keep `Render()` cheap. Cache expensive UI data and rebuild on a timer or on state changes.
