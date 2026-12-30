#nullable enable
using System;
using System.Runtime.InteropServices;
using int32_t = System.Int32;
using int8_t = System.SByte;
using uint_fast16_t = System.UInt32;
using uint_fast32_t = System.UInt32;
using uint16_t = System.UInt16;
using uint32_t = System.UInt32;
using uint8_t = System.Byte;

#pragma warning disable IDE0044 // Add readonly modifier
#pragma warning disable IDE1006 // Naming Styles

namespace TCGE
{
    /// <summary>Change register order if big endian.</summary>
    /// <remarks>Macro receives registers in little endian order.</remarks>
    public struct cpu_registers_s
    {
        /// Define specific bits of Flag register.
        uint8_t f;
        uint8_t a;
        uint16_t bc;
        uint16_t de;
        uint16_t hl;

        /// <summary>Stack pointer</summary>
        uint16_t sp;

        /// <summary>Program counter</summary>
        uint16_t pc;
    }

    public struct count_s
    {
        /// <summary>LCD Timing</summary>
        uint_fast16_t lcd_count;
        /// <summary>Divider Register Counter</summary>
        uint_fast16_t div_count;
        /// <summary>Timer Counter</summary>
        uint_fast16_t tima_count;
        /// <summary>Serial Counter</summary>
        uint_fast16_t serial_count;
        /// <summary>RTC Counter</summary>
        uint_fast32_t rtc_count;
        /// <summary>Cycles LCD has been disabled</summary>
        uint_fast32_t lcd_off_count;
    }

    public struct cart_rtc
    {
        uint8_t sec;
        uint8_t min;
        uint8_t hour;
        uint8_t yday;
        uint8_t high;
    }

#if ENABLE_SOUND
    #region Audio
    struct chan_len_ctr
    {
        uint8_t load;
        uint8_t enabled;
        uint32_t counter;
        uint32_t inc;
    }

    struct chan_vol_env
    {
        uint8_t step;
        uint8_t up;
        uint32_t counter;
        uint32_t inc;
    }

    struct chan_freq_sweep
    {
        uint8_t rate;
        uint8_t shift;
        uint8_t down;
        uint16_t freq;
        uint32_t counter;
        uint32_t inc;
    }

    /// <summary>512 bytes.</summary>
    struct chan
    {
        uint8_t enabled;
        uint8_t powered;
        uint8_t on_left;
        uint8_t on_right;

        uint8_t volume;
        uint8_t volume_init;

        uint16_t freq;
        uint32_t freq_counter;
        uint32_t freq_inc;

        int32_t val;

        chan_len_ctr len;
        chan_vol_env env;
        chan_freq_sweep sweep;

        [StructLayout(LayoutKind.Explicit)]
        struct wave
        {
            struct square_t
            {
                uint8_t duty;
                uint8_t duty_counter;
            }

            struct noise_t
            {
                uint16_t lfsr_reg;
                uint8_t lfsr_wide;
                uint8_t lfsr_div;
            }

            struct sample_t
            {
                uint8_t sample;
            }

            [FieldOffset(0)] square_t square;
            [FieldOffset(0)] noise_t noise;
            [FieldOffset(0)] sample_t sample;
        }
    }

    public struct minigb_apu_ctx
    {
        unsafe fixed byte chans[4 * 512];
        int32_t vol_l, vol_r;

        /// <summary>Memory holding audio registers between 0xFF10 and 0xFF3F inclusive.</summary>
        unsafe fixed uint8_t audio_mem[0xFF3F - 0xFF10 + 1]; // AUDIO_MEM_SIZE
    }
    #endregion // Audio
#endif // ENABLE_SOUND

    public struct gb_s
    {
        /// <inheritdoc cref="LibPeanutGB.gb_rom_read_fn(ref gb_s, uint_fast16_t)"/>
        public IntPtr gb_rom_read;

        /// <inheritdoc cref="LibPeanutGB.gb_cart_ram_read_fn(ref gb_s, uint_fast16_t)"/>
        public IntPtr gb_cart_ram_read;

        /// <inheritdoc cref="LibPeanutGB.gb_cart_ram_write_fn(ref gb_s, uint_fast16_t, uint8_t)"/>
        public IntPtr gb_cart_ram_write;

        /// <inheritdoc cref="LibPeanutGB.gb_error_fn(ref gb_s, gb_error_e, uint16_t)"/>
        public IntPtr gb_error;

        /// <inheritdoc cref="LibPeanutGB.gb_serial_tx_fn(ref gb_s, uint8_t)"/>
        public IntPtr gb_serial_tx;
        /// <inheritdoc cref="LibPeanutGB.gb_serial_rx_fn(ref gb_s, ref uint8_t)"/>
		public IntPtr gb_serial_rx;

        /// <inheritdoc cref="LibPeanutGB.gb_bootrom_read_fn(ref gb_s, uint_fast16_t)"/>
        public IntPtr gb_bootrom_read;

        [Flags]
        public enum gb_flags : byte
        {
            gb_halt = 1 << 0,
            gb_ime = 1 << 1,
            /// <summary>
            /// gb_frame is set when 0.016742706298828125 seconds have
            /// passed. It is likely that a new frame has been drawn since
            /// then, but it is possible that the LCD was switched off and
            /// nothing was drawn.
            /// </summary>
            gb_frame = 1 << 2,
            lcd_blank = 1 << 3,
            /// <summary>Set if MBC3O cart is used.</summary>
            cart_is_mbc3O = 1 << 4,
        }

        public gb_flags flags;

        /// Cartridge information:
        /// <summary>Memory Bank Controller (MBC) type.</summary>
        public int8_t mbc;
        /// <summary>Whether the MBC has internal RAM.</summary>
        public uint8_t cart_ram;
        /// <summary>Number of ROM banks in cartridge.</summary>
        public uint16_t num_rom_banks_mask;
        /// <summary>Number of RAM banks in cartridge. Ignore for MBC2.</summary>
        public uint8_t num_ram_banks;

        public uint16_t selected_rom_bank;
        /// <summary>WRAM and VRAM bank selection not available.</summary>
        public uint8_t cart_ram_bank;
        public uint8_t enable_cart_ram;
        /// <summary>Cartridge ROM/RAM mode select.</summary>
        public uint8_t cart_mode_select;

        public cart_rtc rtc_latched, rtc_real;

        public cpu_registers_s cpu_reg;
        //struct gb_registers_s gb_reg;
        public count_s counter;

        public unsafe fixed uint8_t wram[0x2000];		// 8192	WRAM_SIZE
        public unsafe fixed uint8_t vram[0x2000];		// 8192 VRAM_SIZE
        public unsafe fixed uint8_t oam[0x0100];		//  256 HRAM_IO_SIZE
        public unsafe fixed uint8_t hram_io[0x00A0];	//  160 OAM_SIZE

        public struct display_t
        {
            /// <inheritdoc cref="LibPeanutGB.lcd_draw_line_fn(ref gb_s, ref uint8_t, uint_fast16_t)"/>
            public IntPtr lcd_draw_line;

            /// Palettes
            public /*uint bg_palette;*/ unsafe fixed uint8_t bg_palette[4];
            public /*ulong sp_palette;*/ unsafe fixed uint8_t sp_palette[8];

            public uint8_t window_clear;
            public uint8_t WY;

            /// <summary>Only support 30fps frame skip.</summary>
            public byte frame_skip_count__interlace_count;
        }

        public display_t display;

        /// <summary>
        /// Variables that may be modified directly by the front-end.
        /// This method seems to be easier and possibly less overhead than
        /// calling a function to modify these variables each time.
        /// </summary>
		/// <remarks>None of this is thread-safe.</remarks>
        public struct direct_t
        {
            /// <summary>
            /// Set to enable interlacing. Interlacing will start immediately
            /// (at the next line drawing).
            /// </summary>
            public byte interlace__frame_skip;
            public joypad joypad_bits;

            /// <summary>Implementation defined data. Set to NULL if not required.</summary>
            public IntPtr priv;

            /// <inheritdoc cref="priv"/>
            public readonly priv_t Priv => Marshal.PtrToStructure<priv_t>(priv);
        }

        public direct_t direct;
    }
}
