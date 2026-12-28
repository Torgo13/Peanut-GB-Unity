#nullable enable
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TCGE
{
    [RequireComponent(typeof(Button))]
    public class CanvasSampleSaveFileText : MonoBehaviour, IPointerDownHandler
    {
#if UNITY_WEBGL
        /// <summary>Browser plugin should be called in OnPointerDown.</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            FileBrowser.SaveFilePanelAsync();
        }
#else
        public void OnPointerDown(PointerEventData eventData) { /**/ }

        /// <summary>Listen to OnClick event in standlone builds.</summary>
        void Start()
        {
            GetComponent<Button>().onClick.AddListener(FileBrowser.SaveFilePanelAsync);
        }
#endif // UNITY_WEBGL
    }
}
