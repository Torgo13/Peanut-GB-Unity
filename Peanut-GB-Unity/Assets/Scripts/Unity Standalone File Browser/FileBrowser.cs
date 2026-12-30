#nullable enable
using SFB;
using UnityEngine;

namespace TCGE
{
    public static class FileBrowser
    {
        static readonly ExtensionFilter romFiles = new ExtensionFilter("ROM Files", "gb", "cgb", "gbc");
        static readonly ExtensionFilter saveFiles = new ExtensionFilter("Save Files", "sav");

        static readonly ExtensionFilter[] extensions = { romFiles, saveFiles, };
        static readonly ExtensionFilter[] saveExtensions = { saveFiles, };

        public static void OpenFilePanelAsync()
        {
#if UNITY_WEBGL
            StandaloneFileBrowserWebGL.OpenFilePanelAsync(extensions, multiselect: false,
                static result =>
                {
                    switch (result.Status)
                    {
                        case WebGLFileBrowserStatus.Success:
                            break;
                        case WebGLFileBrowserStatus.BlockedByBrowser:
                            Debug.LogWarning(result.ErrorMessage);
                            return;
                        case WebGLFileBrowserStatus.Error:
                            Debug.LogError(result.ErrorMessage);
                            return;
                        default:
                            Debug.LogAssertion(result.ErrorMessage);
                            return;
                    }

                    if (result.Files == null
                        || result.Files.Length == 0
                        || result.Files[0] == null
                        || string.IsNullOrEmpty(result.Files[0].ObjectUrl))
                        return;

                    try
                    {
                        _ = ReadAndRelease(result.Files[0]);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogException(e);
                    }

                    static async Awaitable ReadAndRelease(WebGLFileReference file)
                    {
                        var request = UnityEngine.Networking.UnityWebRequest.Get(file.ObjectUrl);
                        await request.SendWebRequest();

                        if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
                        {
                            if (file.Name.EndsWith(saveExtensions[0].Extensions[0],
                                System.StringComparison.OrdinalIgnoreCase))
                            {                                
                                if (PeanutGB.OverwriteSave(request.downloadHandler.nativeData))
                                    PeanutGB.gb.Reset();
                            }
                            else
                            {
                                PeanutGB.Init(request.downloadHandler.nativeData);
                            }
                        }

                        StandaloneFileBrowserWebGL.Release(file);
                    }
                });
#else
            StandaloneFileBrowser.OpenFilePanelAsync("Load ROM...", string.Empty, extensions, multiselect: false,
                static paths =>
                {
                    if (paths == null || paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
                        return;

                    try
                    {
                        if (paths[0].EndsWith(saveExtensions[0].Extensions[0],
                            System.StringComparison.OrdinalIgnoreCase))
                        {
                            _ = System.IO.File.ReadAllBytesAsync(paths[0]).ContinueWith(
                                static t =>
                                {
                                    if (PeanutGB.OverwriteSave(t.Result))
                                        PeanutGB.gb.Reset();
                                });
                        }
                        else
                        {
                            _ = System.IO.File.ReadAllBytesAsync(paths[0]).ContinueWith(
                                static t => PeanutGB.Init(t.Result));
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogException(e);
                    }
                });
#endif // UNITY_WEBGL
        }

        public static void SaveFilePanelAsync()
        {
            if (!PeanutGB.GetName(out string name))
                return;

#if UNITY_WEBGL
            if (!PeanutGB.GetSave(out byte[] bytes))
                return;

            string fileName = name + "." + saveExtensions[0].Extensions[0];
            StandaloneFileBrowserWebGL.SaveFileAsync(fileName, bytes,
                static result => Debug.LogAssertion(result.Status));
#else
            StandaloneFileBrowser.SaveFilePanelAsync("Save file...", string.Empty, name, saveExtensions,
                static path =>
                {
                    if (string.IsNullOrEmpty(path))
                        return;
                        
                    if (!PeanutGB.GetSave(out byte[] bytes))
                        return;

                    try
                    {
                        _ = System.IO.File.WriteAllBytesAsync(path, bytes);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogException(e);
                    }
                });
#endif // UNITY_WEBGL
        }
    }
}
