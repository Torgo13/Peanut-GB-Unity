#nullable enable
using UnityEngine;

namespace TCGE
{
    static class PeanutGBFileBrowserBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void PeanutGBFileBrowserBridgeInit()
        {
            FileBrowser.InitDelegates(PeanutGB.Init, PeanutGB.Save, PeanutGB.GetName, PeanutGB.GetSave);
        }
    }
}
