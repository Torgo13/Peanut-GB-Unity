#define ENABLE_LCD
#nullable enable
using System.Runtime.InteropServices;
using audio_sample_t = System.Int16;
using IntPtr = System.IntPtr;
using size_t = System.IntPtr;
using uint_fast32_t = System.UInt32;
using uint16_t = System.UInt16;
using uint8_t = System.Byte;

namespace TCGE
{
    public static partial class LibPeanutGB
    {
#if UNITY_EDITOR
        const string __DllName = "PeanutGB";
#else
        const string __DllName = "__Internal";
#endif // UNITY_EDITOR

        #region Function prototypes: Required functions
        /// <summary>
        /// Initialises the emulator context to a known state. Call this before calling
        /// any other peanut-gb function.
        /// To reset the emulator, you can call <see cref="Reset"/> instead.
        /// </summary>
        /// <param name="gb">Allocated emulator context. Must not be NULL.</param>
        /// <param name="gb_rom_read">Pointer to function that reads ROM data. ROM banking is
        /// already handled by Peanut-GB. Must not be NULL.</param>
        /// <param name="gb_cart_ram_read">Pointer to function that reads Cart RAM. Must not be NULL.</param>
        /// <param name="gb_cart_ram_write">Pointer to function to writes to Cart RAM. Must not be NULL.</param>
        /// <param name="gb_error">Pointer to function that is called when an unrecoverable
        /// error occurs. Must not be NULL. Returning from this
        /// function is undefined and will result in SIGABRT.</param>
        /// <param name="priv">Private data that is stored within the emulator context. Set to NULL if unused.</param>
        /// <returns>0 on success or an enum that describes the error.</returns>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_init", ExactSpelling = true)]
        public static extern gb_init_error_e Init(this ref gb_s gb,
            IntPtr gb_rom_read,
#if WALNUT
            IntPtr gb_rom_read16,
            IntPtr gb_rom_read32,
#endif // WALNUT
            IntPtr gb_cart_ram_read,
            IntPtr gb_cart_ram_write,
            IntPtr gb_error,
            ref priv_t priv);

        /// <summary>
        /// Executes the emulator and runs for the duration of time equal to one frame.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
#if WALNUT
        public static void RunFrame(ref gb_s gb) => gb.RunFrameDualfetch();

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_run_frame_dualfetch", ExactSpelling = true)]
        public static extern void RunFrameDualfetch(this ref gb_s gb);
#else
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_run_frame", ExactSpelling = true)]
        public static extern void RunFrame(this ref gb_s gb);
#endif // WALNUT

        /// <summary>
        /// Internal function used to step the CPU. Used mainly for testing.
        /// Use <see cref="RunFrame"/> instead.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        internal static extern void __gb_step_cpu(ref gb_s gb);
        #endregion // Function prototypes: Required functions

        #region Function prototypes: Optional Functions
        /// <summary>
        /// Reset the emulator, like turning the Game Boy off and on again.
        /// This function can be called at any time.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_reset", ExactSpelling = true)]
        public static extern void Reset(this ref gb_s gb);

#if ENABLE_LCD
        /// <summary>
        /// Initialises the display context of the emulator. Only available when
        /// ENABLE_LCD is defined to a non-zero value.
        /// The pixel data sent to lcd_draw_line comes with both shade and layer data.
        /// The first two least significant bits are the shade data (black, dark, light,
        /// white). Bits 4 and 5 are layer data (OBJ0, OBJ1, BG), which can be used to
        /// add more colours to the game in the same way that the Game Boy Color does to
        /// older Game Boy games.
        /// This function can be called at any time.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <param name="lcd_draw_line">Pointer to function that draws the 2-bit pixel data on the line
        /// "line". Must not be NULL.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_init_lcd", ExactSpelling = true)]
        public static extern void InitLCD(this ref gb_s gb,
            IntPtr lcd_draw_line);
#endif

        /// <summary>
        /// Initialises the serial connection of the emulator. This function is optional,
        /// and if not called, the emulator will assume that no link cable is connected
        /// to the game.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <param name="gb_serial_tx">Pointer to function that transmits a byte of data over
        /// the serial connection. Must not be NULL.</param>
        /// <param name="gb_serial_rx">Pointer to function that receives a byte of data over the
        /// serial connection. If no byte is received,
        /// return GB_SERIAL_RX_NO_CONNECTION. Must not be NULL.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void gb_init_serial(ref gb_s gb,
            IntPtr gb_serial_tx,
            IntPtr gb_serial_rx);

        /// <summary>
        /// Obtains the save size of the game (size of the Cart RAM). Required by the
        /// frontend to allocate enough memory for the Cart RAM.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <param name="ram_size">Pointer to size_t variable that will be set to the size of
        /// the Cart RAM in bytes. Must not be NULL.
        /// If the Cart RAM is not battery backed, this will be set to 0.
        /// If the Cart RAM size is invalid or unknown, this will not be
        /// set.</param>
        /// <returns>0 on success, or -1 if the RAM size is invalid or unknown.</returns>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_get_save_size_s", ExactSpelling = true)]
        public static extern int GetSaveSize(this ref gb_s gb, out size_t ram_size);

        /// <summary>
        /// Deprecated. Use <see cref="GetSaveSize"/> instead.
        /// Obtains the save size of the game(size of the Cart RAM). Required by the
        /// frontend to allocate enough memory for the Cart RAM.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <returns>Size of the Cart RAM in bytes. 0 if Cartridge has not battery
        /// backed RAM.
        /// 0 is also returned on invalid or unknown RAM size.</returns>
        [System.Obsolete]
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern uint_fast32_t gb_get_save_size(ref gb_s gb);

        /// <summary>
        /// Calculates and returns a hash of the game header in the same way the Game
        /// Boy Color does for colourising old Game Boy games. The frontend can use this
        /// hash to automatically set a colour palette.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <returns>Hash of the game header.</returns>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern uint8_t gb_colour_hash(ref gb_s gb);

        /// <summary>
        /// Returns the title of ROM.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <param name="title_str">Allocated string at least 16 characters.</param>
        /// <returns>Pointer to start of string, null terminated.</returns>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_get_rom_name", ExactSpelling = true)]
        public static extern IntPtr GetROMName(this ref gb_s gb, ref byte title_str);

        /// <summary>
        /// Deprecated. Will be removed in the next major version.
        /// RTC is ticked internally and this function has no effect.
        /// </summary>
        [System.Obsolete]
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void gb_tick_rtc(ref gb_s gb);

        /// <summary>
        /// Set initial values in RTC.
        /// Should be called after <see cref="Init"/>.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <param name="time">Time structure with date and time.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void gb_set_rtc(ref gb_s gb, ref tm time);

        /// <summary>
        /// Use boot ROM on reset. <see cref="Reset"/> must be called for this to take affect.
        /// </summary>
        /// <param name="gb">An initialised emulator context. Must not be NULL.</param>
        /// <param name="gb_bootrom_read">Function pointer to read boot ROM binary.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "gb_set_bootrom", ExactSpelling = true)]
        public static extern void SetBootrom(this ref gb_s gb, IntPtr gb_bootrom_read);
        #endregion // Function prototypes: Optional Functions

#if AUDIO
        #region Audio
        /// <summary>
        /// Fill allocated buffer <paramref name="stream"/> with AUDIO_SAMPLES_TOTAL number of 16-bit
        /// signed samples (native endian order) in stereo interleaved format.
        /// Each call corresponds to the time taken for each VSYNC in the Game Boy.
        /// </summary>
        /// <param name="ctx">Library context. Must be initialised with <see cref="minigb_apu_audio_init"/>.</param>
        /// <param name="stream">Allocated pointer to store audio samples. Must be at least
        /// AUDIO_SAMPLES_TOTAL in size.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void minigb_apu_audio_callback(ref minigb_apu_ctx ctx,
		    ref audio_sample_t stream);

        /// <summary>
        /// Read audio register at given address <paramref name="addr"/>.
        /// </summary>
        /// <param name="ctx">Library context. Must be initialised with <see cref="minigb_apu_audio_init"/>.</param>
        /// <param name="addr">Address of registers to read. Must be within 0xFF10 and 0xFF3F,
        /// inclusive.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern uint8_t minigb_apu_audio_read(ref minigb_apu_ctx ctx, uint16_t addr);

        /// <summary>
        /// Write "val" to audio register at given address "addr".
        /// </summary>
        /// <param name="ctx">Library context. Must be initialised with <see cref="minigb_apu_audio_init"/>.</param>
        /// <param name="addr">Address of registers to read. Must be within 0xFF10 and 0xFF3F,
        /// inclusive.</param>
        /// <param name="val">Value to write to address.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void minigb_apu_audio_write(ref minigb_apu_ctx ctx,
		    uint16_t addr, uint8_t val);

        /// <summary>
        /// Initialise audio driver.
        /// </summary>
        /// <param name="ctx">Library context.</param>
        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void minigb_apu_audio_init(ref minigb_apu_ctx ctx);
        #endregion // Audio

        [DllImport(__DllName, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern ref minigb_apu_ctx audio_ctx();
#endif // AUDIO
    }
}
