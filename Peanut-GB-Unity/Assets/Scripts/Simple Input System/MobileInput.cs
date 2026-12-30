#nullable enable
using UnityEngine;

namespace TCGE
{
    public class MobileInput : MonoBehaviour
    {
        [SerializeField] private PeanutGB peanutGB = null!;

        protected void Start()
        {
            if (!Application.isMobilePlatform)
            {
                gameObject.SetActive(false);
            }
        }

        protected void Update()
        {
            // SimpleInput already has a deadzone for axis input
            const float threshold = 0f;
            float x = SimpleInput.GetAxisRaw("Horizontal");
            float y = SimpleInput.GetAxisRaw("Vertical");

            if (SimpleInput.GetKey(KeyCode.L))
                peanutGB.Button((int)joypad.JOYPAD_A);
            if (SimpleInput.GetKey(KeyCode.K))
                peanutGB.Button((int)joypad.JOYPAD_B);
            if (SimpleInput.GetKey(KeyCode.RightShift))
                peanutGB.Button((int)joypad.JOYPAD_SELECT);
            if (SimpleInput.GetKey(KeyCode.Return))
                peanutGB.Button((int)joypad.JOYPAD_START);

            if (x > threshold)
                peanutGB.Button((int)joypad.JOYPAD_RIGHT);
            else if (x < -threshold)
                peanutGB.Button((int)joypad.JOYPAD_LEFT);

            if (y > threshold)
                peanutGB.Button((int)joypad.JOYPAD_UP);
            else if (y < -threshold)
                peanutGB.Button((int)joypad.JOYPAD_DOWN);
        }
    }
}
