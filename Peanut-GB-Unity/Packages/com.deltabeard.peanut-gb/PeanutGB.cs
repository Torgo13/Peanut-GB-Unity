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
        [SerializeField] private TextAsset? bootRom;
        #endregion // Public Fields

        #region Private Fields
        /// <summary>Call <see cref="Texture2D.Apply()"/> to update the GPU copy
        /// with the contents of <see cref="priv_t.screenBufferBytes"/>.</summary>
        private Texture2D screenBuffer = null!;
        private joypad joypadBits = joypad.JOYPAD_DEFAULT;
        private bool running = true;
        private bool updateScreen;
        private Speed speed;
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
                mipChain: false, linear: false)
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

#if ENABLE_SOUND
            minigb_apu_audio_init(ref audio_ctx());

            GameObject go = gameObject;
            if (!go.TryGetComponent(out AudioSource audioSource))
                audioSource = go.AddComponent<AudioSource>();

#if UNITY_WEBGL
            const int AUDIO_SAMPLE_RATE = 32_768;

            /* Number of audio samples in each channel. */
            const int AUDIO_SAMPLES = (int)(AUDIO_SAMPLE_RATE / VERTICAL_SYNC);

            audioSource.clip = AudioClip.Create("PeanutGBAudio",
                lengthSamples: AUDIO_SAMPLES, channels: 2, frequency: AUDIO_SAMPLE_RATE, stream: true,
                static data =>
                {
                    var stream = new Unity.Collections.NativeArray<short>(data.Length,
                        Unity.Collections.Allocator.Temp,
                        Unity.Collections.NativeArrayOptions.UninitializedMemory).AsSpan();

                    minigb_apu_audio_callback(ref audio_ctx(), ref stream[0]);
                    for (int i = 0; i < data.Length; i++)
                    {
                        data[i] = stream[i] / (float)(1 + short.MaxValue);
                    }
                });

            audioSource.Play();
#endif // UNITY_WEBGL
#endif // ENABLE_SOUND
        }

        protected void OnDestroy()
        {
            priv.Dispose();
            Destroy(screenBuffer);
        }

#if ENABLE_SOUND
#if UNITY_WEBGL
#else
        /// <summary>Not supported on the Web platform.</summary>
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
#endif // UNITY_WEBGL
#endif // ENABLE_SOUND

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

            if (Input.GetKey(KeyCode.L))
                joypadBits &= ~joypad.JOYPAD_A;
            if (Input.GetKey(KeyCode.K))
                joypadBits &= ~joypad.JOYPAD_B;
            if (Input.GetKey(KeyCode.RightShift))
                joypadBits &= ~joypad.JOYPAD_SELECT;
            if (Input.GetKey(KeyCode.Return))
                joypadBits &= ~joypad.JOYPAD_START;

            if (x > threshold)
                joypadBits &= ~joypad.JOYPAD_RIGHT;
            else if (x < -threshold)
                joypadBits &= ~joypad.JOYPAD_LEFT;
            
            if (y > threshold)
                joypadBits &= ~joypad.JOYPAD_UP;
            else if (y < -threshold)
                joypadBits &= ~joypad.JOYPAD_DOWN;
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
            if (!running || priv.rom == IntPtr.Zero)
                return;

            RunFrame();
        }
        #endregion // MonoBehaviour

        #region Static
        public static bool Init(System.ReadOnlySpan<byte> rom,
            System.ReadOnlySpan<byte> sav = default)
        {
            priv.rom.Free();
            priv.rom = Marshal.AllocHGlobal(rom.Length);
            rom.CopyTo(priv.rom.AsSpan(rom.Length));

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

            _ = OverwriteSave(sav);

            if (priv.bootrom != IntPtr.Zero)
            {
                gb.SetBootrom(priv.bootrom);
            }

            gb.InitLCD(Marshal.GetFunctionPointerForDelegate(lcd_draw_line_cb));
            gb.Reset();
            return true;
        }

        public static void Save(System.ReadOnlySpan<byte> sav)
        {
            if (OverwriteSave(sav))
            {
                gb.Reset();
            }
        }

        public static bool OverwriteSave(System.ReadOnlySpan<byte> sav)
        {
            if (gb.gb_cart_ram_read == IntPtr.Zero)
                return false;

            if (0 != gb.GetSaveSize(out IntPtr ramSize) || ramSize == IntPtr.Zero)
                return false;

            priv.cart_ram.Free();
            priv.cart_ram = Marshal.AllocHGlobal(ramSize);
            priv.save_size = ramSize;

            if (sav == default || sav.Length != (int)ramSize)
                return false;

            sav.CopyTo(priv.cart_ram.AsSpan(sav.Length));
            return true;
        }

        public static bool GetSave(out byte[] bytes)
        {
            if (priv.save_size == default || priv.cart_ram == default)
            {
                bytes = System.Array.Empty<byte>();
                return false;
            }

            bytes = new byte[(int)priv.save_size];
            Marshal.Copy(priv.cart_ram, bytes, startIndex: 0, length: bytes.Length);
            return true;
        }

        public static bool GetName(out string name)
        {
            if (gb.gb_rom_read == IntPtr.Zero)
            {
                name = string.Empty;
                return false;
            }

            System.Span<byte> titleString = stackalloc byte[17];
            name = Marshal.PtrToStringAnsi(gb.GetROMName(ref titleString[0]));
            return true;
        }
        #endregion // Static

        #region Input
        public void Button(int input)
        {
            joypadBits &= ~(joypad)input;
        }
        #endregion // Input

        protected void RunFrame(bool updateJoypad = true)
        {
            if (updateJoypad)
            {
                gb.direct.joypad_bits = joypadBits;
                joypadBits = joypad.JOYPAD_DEFAULT;
            }

            gb.RunFrame();
            updateScreen = true;
        }

        protected void Speed()
        {
            bool modifiedSpeed = false;

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                modifiedSpeed = speed != default;
                speed = default;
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

            Time.fixedDeltaTime = (float)(speed / VERTICAL_SYNC);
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
                // TODO: Revert to previous frame
                running = false;
            }
        }
    }
}
