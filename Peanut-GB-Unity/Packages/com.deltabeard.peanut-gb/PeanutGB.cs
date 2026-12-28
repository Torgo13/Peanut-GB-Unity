#define ENABLE_LCD
#nullable enable
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using static TCGE.LibPeanutGB;
using IntPtr = System.IntPtr;

namespace TCGE
{
    public class PeanutGB : MonoBehaviour
    {
        #region Public Fields
        [SerializeField] private RawImage rawImage = null!;
        [SerializeField] private TextAsset rom = null!;
        [SerializeField] private TextAsset? bootRom;
        [SerializeField] private AudioSource audioSource = null!;
        #endregion // Public Fields

        #region Private Fields
        /// <summary>Call <see cref="Texture2D.Apply()"/> to update the GPU copy
        /// with the contents of <see cref="priv.screenBufferBytes"/>.</summary>
        private Texture2D screenBuffer = null!;
        private joypad joypadBits = joypad.JOYPAD_DEFAULT;
        private bool running = true;
        private bool updateScreen;
        private int speed;
        #endregion // Private Fields

        #region Static
        public static gb_s gb;
        private static priv_t priv;
        #endregion // Static

        #region MonoBehaviour
        protected void Start()
        {
            Time.fixedDeltaTime = (float)(1.0 / VERTICAL_SYNC);

            #region Canvas
            var canvasScaler = rawImage.GetComponentInParent<CanvasScaler>(includeInactive: true);
            if (canvasScaler != null)
                canvasScaler.referenceResolution = new Vector2(LCD_WIDTH, LCD_HEIGHT);

            RectTransform rt = rawImage.rectTransform;
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, LCD_WIDTH);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, LCD_HEIGHT);

            screenBuffer = new Texture2D(LCD_WIDTH, LCD_HEIGHT, TextureFormat.Alpha8,
                mipChain: false, linear: false, createUninitialized: true)
            {
                filterMode = FilterMode.Point,
            };

            rawImage.texture = screenBuffer;
            priv.screenBufferBytes = screenBuffer.GetRawTextureData<byte>();
            #endregion // Canvas

            if (priv.bootrom == IntPtr.Zero && bootRom != null)
            {
                byte[] bytes = bootRom.bytes;
                priv.bootrom = Marshal.AllocHGlobal(bytes.Length);
                Marshal.Copy(bytes, startIndex: 0, priv.bootrom, bytes.Length);
            }

            if (!Init(rom.bytes))
            {
                Destroy(gameObject);
                return;
            }

#if ZERO
            minigb_apu_audio_init(ref audio_ctx());

            const int AUDIO_SAMPLE_RATE = 32_768;

            /* Number of audio samples in each channel. */
            const int AUDIO_SAMPLES = (int)(AUDIO_SAMPLE_RATE / VERTICAL_SYNC);

            audioSource.clip = AudioClip.Create("PeanutGBAudio",
                lengthSamples: AUDIO_SAMPLES, channels: 2, frequency: AUDIO_SAMPLE_RATE, stream: true,
                static data =>
                {
                    var stream = new NativeArray<short>(data.Length,
                        Allocator.Temp, NativeArrayOptions.UninitializedMemory).AsSpan();

                    minigb_apu_audio_callback(ref audio_ctx(), ref stream[0]);
                    for (int i = 0; i < data.Length; i++)
                    {
                        data[i] = stream[i] / (float)(1 + short.MaxValue);
                    }
                });

            audioSource.Play();
#endif // ZERO
        }

        protected void OnDestroy()
        {
            priv.rom.Free();
            priv.cart_ram.Free();
            priv.bootrom.Free();
            priv.save_size = default;

            Destroy(screenBuffer);
        }

#if ZERO // Not supported on the Web platform.
        protected void OnAudioFilterRead(float[] data, int channels)
        {
            var stream = new NativeArray<short>(data.Length,
                Allocator.Temp, NativeArrayOptions.UninitializedMemory).AsSpan();

            minigb_apu_audio_callback(ref audio_ctx(), ref stream[0]);
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = stream[i] / (float)(1 + short.MaxValue);
            }
        }
#endif // ZERO

        protected void Update()
        {
#if UNITY_WEBGL
#else
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Application.Quit();
            }
#endif // UNITY_WEBGL

            #region Joypad
            const float threshold = 0.125f;
            float x = Input.GetAxisRaw("Horizontal");
            float y = Input.GetAxisRaw("Vertical");

            joypad bits = default;

            if (Input.GetKey(KeyCode.L))
                bits |= joypad.JOYPAD_A;
            if (Input.GetKey(KeyCode.K))
                bits |= joypad.JOYPAD_B;
            if (Input.GetKey(KeyCode.RightShift))
                bits |= joypad.JOYPAD_SELECT;
            if (Input.GetKey(KeyCode.Return))
                bits |= joypad.JOYPAD_START;

            if (x > threshold)
                bits |= joypad.JOYPAD_RIGHT;
            else if (x < -threshold)
                bits |= joypad.JOYPAD_LEFT;
            
            if (y > threshold)
                bits |= joypad.JOYPAD_UP;
            else if (y < -threshold)
                bits |= joypad.JOYPAD_DOWN;

            joypadBits = ~bits;
            #endregion // Joypad

            Speed();
            Increment();

            if (updateScreen)
            {
                screenBuffer.Apply();
                updateScreen = false;
            }
        }

        protected void FixedUpdate()
        {
            if (!running)
                return;

            RunFrame();
        }
        #endregion // MonoBehaviour

        #region Static
        public static bool Init(byte[] rom, byte[]? sav = null)
        {
            priv.rom.Free();
            priv.rom = Marshal.AllocHGlobal(rom.Length);
            Marshal.Copy(rom, startIndex: 0, priv.rom, rom.Length);

            priv.cart_ram.Free();
            priv.save_size = IntPtr.Zero;

            gb_init_error_e error = gb.Init(
                Marshal.GetFunctionPointerForDelegate(gb_rom_read_cb),
#if WALNUT
                Marshal.GetFunctionPointerForDelegate(gb_rom_read16_cb),
                Marshal.GetFunctionPointerForDelegate(gb_rom_read32_cb),
#endif // WALNUT
                Marshal.GetFunctionPointerForDelegate(gb_cart_ram_read_cb),
                Marshal.GetFunctionPointerForDelegate(gb_cart_ram_write_cb),
                Marshal.GetFunctionPointerForDelegate(gb_error_cb),
                ref priv);

            if (error != gb_init_error_e.GB_INIT_NO_ERROR)
            {
                Debug.LogError(error.ToString());
                return false;
            }

            if (0 == gb.GetSaveSize(out IntPtr ramSize) && ramSize != IntPtr.Zero)
            {
                priv.cart_ram = Marshal.AllocHGlobal(ramSize);
                priv.save_size = ramSize;

                if (sav != null && sav.Length == (int)ramSize)
                {
                    Marshal.Copy(sav, startIndex: 0, priv.cart_ram, sav.Length);
                }
            }

            if (priv.bootrom != IntPtr.Zero)
            {
                gb.SetBootrom(priv.bootrom);
            }

            gb.InitLCD(Marshal.GetFunctionPointerForDelegate(lcd_draw_line_cb));
            gb.Reset();
            return true;
        }

        public static byte[] Get()
        {
            if (priv.save_size == default || priv.cart_ram == default)
                return System.Array.Empty<byte>();

            byte[] bytes = new byte[(int)priv.save_size];
            Marshal.Copy(priv.cart_ram, bytes, startIndex: 0, length: bytes.Length);
            return bytes;
        }

        public static string Name()
        {
            System.Span<byte> titleString = stackalloc byte[17];
            return Marshal.PtrToStringAnsi(gb.GetROMName(ref titleString[0]));
        }
        #endregion // Static

        protected void RunFrame(bool updateJoypad = true)
        {
            if (updateJoypad)
            {
                gb.direct.joypad_bits = joypadBits;
            }

            gb.RunFrame();
            updateScreen = true;
        }

        protected void Speed()
        {
            bool modifiedSpeed = false;

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                modifiedSpeed = speed != 0;
                speed = 0;
            }
            else if (Input.GetKeyDown(KeyCode.Equals))
            {
                modifiedSpeed = true;
                speed++;
            }
            else if (Input.GetKeyDown(KeyCode.Minus))
            {
                modifiedSpeed = true;
                speed--;
            }

            if (!modifiedSpeed)
                return;

            speed = Mathf.Clamp(speed, -4, 4);
            float speedMultiplier;
            if (speed == 0)
            {
                speedMultiplier = 1;
            }
            else if (speed > 0)
            {
                speedMultiplier = 1f / (1f + speed);
            }
            else
            {
                speedMultiplier = 1f - speed;
            }

            Time.fixedDeltaTime = (float)(speedMultiplier / VERTICAL_SYNC);
        }

        protected void Increment()
        {
            if (Input.GetKeyDown(KeyCode.Slash))
            {
                running = true;
            }
            else if (Input.GetKeyDown(KeyCode.Period))
            {
                running = false;
                RunFrame();
            }
            else if (Input.GetKeyDown(KeyCode.Colon))
            {
                running = false;
            }
        }
    }
}
