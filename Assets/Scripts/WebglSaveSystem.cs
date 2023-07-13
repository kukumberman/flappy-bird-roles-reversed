using Game.Core;
using System.Runtime.InteropServices;

public sealed class WebglSaveSystem : ISaveSystem
{
#if UNITY_WEBGL
    [DllImport("__Internal")]
    private static extern string LocalStorageGetItem(string key);

    [DllImport("__Internal")]
    private static extern void LocalStorageSetItem(string key, string value);

    [DllImport("__Internal")]
    private static extern void LocalStorageRemoveItem(string key);
#endif

    public string GetString(string key)
    {
        return LocalStorageGetItem(key);
    }

    public void SetString(string key, string value)
    {
        LocalStorageSetItem(key, value);
    }

    public bool Remove(string key)
    {
        LocalStorageRemoveItem(key);

        return true;
    }
}
