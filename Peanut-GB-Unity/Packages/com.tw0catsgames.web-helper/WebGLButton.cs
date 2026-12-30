#nullable enable
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace TCGE
{
    [RequireComponent(typeof(Button))]
    public abstract class WebGLButton : MonoBehaviour, IPointerDownHandler
    {
        public abstract void Action();

#if UNITY_WEBGL
        public void OnPointerDown(PointerEventData eventData)
        {
            Action();
        }
#else
        public void OnPointerDown(PointerEventData eventData) { /**/ }

        protected void Start()
        {
            GetComponent<Button>().onClick.AddListener(Action);
        }
#endif // UNITY_WEBGL
    }
}
