#nullable enable
using SFB;
using UnityEngine;

namespace TCGE
{
    public static class FileBrowser
    {
        #region Extensions
        static readonly ExtensionFilter romFiles = new ExtensionFilter("ROM Files", "gb", "cgb", "gbc");
        static readonly ExtensionFilter saveFiles = new ExtensionFilter("Save Files", "sav");

        static readonly ExtensionFilter[] extensions = { romFiles, saveFiles, };
        static readonly ExtensionFilter[] saveExtensions = { saveFiles, };
        #endregion // Extensions

        #region Delegates
        public delegate bool InitDelegate(System.ReadOnlySpan<byte> data, System.ReadOnlySpan<byte> save = default);
        public delegate void SaveDelegate(System.ReadOnlySpan<byte> save);
        public delegate bool GetNameDelegate(out string name);
        public delegate bool GetSaveDelegate(out byte[] save);

        static InitDelegate Init = null!;
        static SaveDelegate Save = null!;
        static GetNameDelegate GetName = null!;
        static GetSaveDelegate GetSave = null!;

        public static void InitDelegates(InitDelegate init, SaveDelegate save,
            GetNameDelegate getName, GetSaveDelegate getSave)
        {
            Init = init;
            Save = save;
            GetName = getName;
            GetSave = getSave;
        }
        #endregion // Delegates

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
                                Save(request.downloadHandler.nativeData);
                            }
                            else
                            {
                                Init(request.downloadHandler.nativeData);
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
                                static t => Save(t.Result));
                        }
                        else
                        {
                            _ = System.IO.File.ReadAllBytesAsync(paths[0]).ContinueWith(
                                static t => Init(t.Result));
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
            if (!GetName(out string name))
                return;

#if UNITY_WEBGL
            if (!GetSave(out byte[] bytes))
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
                        
                    if (!GetSave(out byte[] bytes))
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
