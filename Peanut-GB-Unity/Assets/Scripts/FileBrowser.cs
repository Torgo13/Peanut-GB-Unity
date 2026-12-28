#nullable enable
using SFB;
using UnityEngine;
using UnityEngine.Networking;

namespace TCGE
{
    public class FileBrowser : MonoBehaviour
    {
        #region MonoBehaviour
#if UNITY_WEBGL
#else
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                OpenFilePanelAsync();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SaveFilePanelAsync();
            }
        }
#endif // UNITY_WEBGL
        #endregion // MonoBehaviour

        static readonly ExtensionFilter[] extensions =
        {
            new ExtensionFilter("ROM Files", "gb", "cgb", "bytes"),
        };

        static readonly ExtensionFilter[] saveExtensions =
        {
            new ExtensionFilter("Save Files", "sav"),
        };

        public static void OpenFilePanelAsync()
        {
#if UNITY_WEBGL
            StandaloneFileBrowserWebGL.OpenFilePanelAsync(extensions, multiselect: false, static result =>
            {
                switch (result.Status)
                {
                    case WebGLFileBrowserStatus.Success:
                        break;
                    case WebGLFileBrowserStatus.BlockedByBrowser:
                        Debug.LogWarning(result.ErrorMessage);
                        return;
                    default:
                        return;
                }

                if (result.Files.Length == 0)
                    return;

                _ = ReadAndRelease(result.Files[0]);

                static async Awaitable ReadAndRelease(WebGLFileReference file)
                {
                    var request = UnityWebRequest.Get(file.ObjectUrl);
                    await request.SendWebRequest();

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        PeanutGB.Init(request.downloadHandler.data);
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

                    _ = System.IO.File.ReadAllBytesAsync(paths[0])
                        .ContinueWith(static t => PeanutGB.Init(t.Result));
                });
#endif // UNITY_WEBGL
        }

        public static void SaveFilePanelAsync()
        {
#if UNITY_WEBGL
            byte[] bytes = PeanutGB.Get();
            if (bytes.Length == 0)
                return;

            var fileName = PeanutGB.Name() + "." + saveExtensions[0].Extensions[0];
            StandaloneFileBrowserWebGL.SaveFileAsync(fileName, bytes,
                static result => Debug.Log(result.Status));
#else
            StandaloneFileBrowser.SaveFilePanelAsync("Save file...", string.Empty, PeanutGB.Name(), saveExtensions,
                static path =>
                {
                    if (string.IsNullOrEmpty(path))
                        return;

                    byte[] bytes = PeanutGB.Get();
                    if (bytes.Length == 0)
                        return;

                    _ = System.IO.File.WriteAllBytesAsync(path, bytes);
                });
#endif // UNITY_WEBGL
        }
    }
}
