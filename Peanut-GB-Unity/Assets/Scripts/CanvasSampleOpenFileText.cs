#nullable enable
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TCGE
{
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

        void Start()
        {
            GetComponent<Button>().onClick.AddListener(FileBrowser.OpenFilePanelAsync);
        }
#endif // UNITY_WEBGL
    }
}
