#nullable enable
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TCGE
{
    /// <summary>
    /// <see href="https://github.com/shiena/UnityStandaloneFileBrowser/blob/a52ecf62442ab8afa9e19251efd92c3d71f94605/Packages/StandaloneFileBrowser/Samples~/CanvasSample/CanvasSampleOpenFileText.cs"/>
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class CanvasSampleOpenFileText : MonoBehaviour, IPointerDownHandler
    {
#if UNITY_WEBGL
        public void OnPointerDown(PointerEventData eventData)
        {
            FileBrowser.OpenFilePanelAsync();
        }
#else
        public void OnPointerDown(PointerEventData eventData) { /**/ }

        protected void Start()
        {
            GetComponent<Button>().onClick.AddListener(FileBrowser.OpenFilePanelAsync);
        }
#endif // UNITY_WEBGL
    }
}
