using System;
using System.Threading;

namespace OperatorPack;

internal sealed class ReloadSafety
{
    private readonly string _activeTokenKey;
    private int _cleanupStarted;
    private string _token;

    public ReloadSafety(string pluginId)
    {
        _activeTokenKey = $"{pluginId}.ActiveInstanceToken";
    }

    public bool CleanupStarted => Volatile.Read(ref _cleanupStarted) != 0;

    public void ClaimCurrentInstance()
    {
        _token = Guid.NewGuid().ToString("N");
        AppDomain.CurrentDomain.SetData(_activeTokenKey, _token);
        Volatile.Write(ref _cleanupStarted, 0);
    }

    public bool IsCurrentInstance()
    {
        return !CleanupStarted
            && AppDomain.CurrentDomain.GetData(_activeTokenKey) is string activeToken
            && activeToken == _token;
    }

    public bool TryBeginCleanup()
    {
        return Interlocked.Exchange(ref _cleanupStarted, 1) == 0;
    }

    public void ClearCurrentTokenIfOwned()
    {
        if (AppDomain.CurrentDomain.GetData(_activeTokenKey) is string activeToken && activeToken == _token)
            AppDomain.CurrentDomain.SetData(_activeTokenKey, null);
    }
}
