#nullable enable
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TCGE
{
    [RequireComponent(typeof(Button))]
    public class FullScreen : MonoBehaviour, IPointerDownHandler
    {
#if UNITY_WEBGL
        public void OnPointerDown(PointerEventData eventData)
        {
            WebGLSupport.WebGLWindow.SwitchFullscreen();
        }
#else
        public void OnPointerDown(PointerEventData eventData) { /**/ }

        protected void Start()
        {
            GetComponent<Button>().onClick.AddListener(WebGLSupport.WebGLWindow.SwitchFullscreen);
        }
#endif // UNITY_WEBGL
    }
}
