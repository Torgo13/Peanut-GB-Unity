#nullable enable
using System.Runtime.InteropServices;
using UnityEngine;
using uint_fast16_t = System.UInt32;
using uint_fast32_t = System.UInt32;
using uint_fast8_t = System.UInt32;
using uint16_t = System.UInt16;
using uint32_t = System.UInt32;
using uint8_t = System.Byte;

#pragma warning disable IDE1006 // Naming Styles

namespace TCGE
{
    public static partial class LibPeanutGB
    {
        /// <summary>
        /// Return byte from ROM at given address.
        /// </summary>
        /// <param name="gb">emulator context</param>
        /// <param name="addr">address</param>
        /// <returns>byte at address in ROM</returns>
        [AOT.MonoPInvokeCallback(typeof(gb_rom_read_delegate))]
        public static uint8_t gb_rom_read_fn(ref gb_s gb, uint_fast32_t addr)
        {
            return gb.direct.Priv.rom.ReadByte(addr);
        }

#if WALNUT
        [AOT.MonoPInvokeCallback(typeof(gb_rom_read16_delegate))]
        public static uint16_t gb_rom_read16_fn(ref gb_s gb, uint_fast32_t addr)
        {
            //return (uint16_t)Marshal.ReadInt16(gb.direct.priv[0].rom, (int)addr);
            var rom_data = gb.direct.priv[0].Rom;
            var src = System.IntPtr.Add(rom_data, (int)addr);

            // Alignment check, not required for all platforms. ESP32 series mcu flash memory and psram sources *require* this
            /*if (((ulong)src & 1) != 0)
            {
                // fallback to safe 8-bit reads when not aligned
                return (uint16_t)(((uint16_t)rom_data[addr]) | ((uint16_t)rom_data[1 + addr] << 8));
            }*/

            return ((Ptr<uint16_t>)src)[0];
        }

        [AOT.MonoPInvokeCallback(typeof(gb_rom_read32_delegate))]
        public static uint32_t gb_rom_read32_fn(ref gb_s gb, uint_fast32_t addr)
        {
            //return (uint32_t)Marshal.ReadInt32(gb.direct.priv[0].rom, (int)addr);
            var rom_data = gb.direct.priv[0].Rom;
            var src = System.IntPtr.Add(rom_data, (int)addr);

            // ESP32 series MCUs flash & PSRAM require 32-bit alignment for word loads
            /*if (((ulong)src & 3) != 0)
            {
                // Safe fallback
                return (uint32_t)rom_data[addr]
                      | ((uint32_t)rom_data[1 + addr] << 8)
                      | ((uint32_t)rom_data[2 + addr] << 16)
                      | ((uint32_t)rom_data[3 + addr] << 24);
            }*/

            // Aligned fast path
            return ((Ptr<uint32_t>)src)[0];
        }
#endif // WALNUT

        /// <summary>
        /// Return byte from cart RAM at given address.
        /// </summary>
        /// <param name="gb">emulator context</param>
        /// <param name="addr">address</param>
        /// <returns>byte at address in RAM</returns>
        [AOT.MonoPInvokeCallback(typeof(gb_cart_ram_read_delegate))]
        public static uint8_t gb_cart_ram_read_fn(ref gb_s gb, uint_fast32_t addr)
        {
            return gb.direct.Priv.cart_ram.ReadByte(addr);
        }

        /// <summary>
        /// Write byte to cart RAM at given address.
        /// </summary>
        /// <param name="gb">emulator context</param>
        /// <param name="addr">address</param>
        /// <param name="val">value to write to address in RAM</param>
        [AOT.MonoPInvokeCallback(typeof(gb_cart_ram_write_delegate))]
        public static void gb_cart_ram_write_fn(ref gb_s gb, uint_fast32_t addr, uint8_t val)
        {
            gb.direct.Priv.cart_ram.WriteByte(val, addr);
        }

        static readonly string[] gb_err_str = {
            "UNKNOWN",
            "INVALID OPCODE",
            "INVALID READ",
            "INVALID WRITE",
            "",
        };

        /// <summary>
        /// Notify front-end of error.
        /// </summary>
        /// <param name="gb">emulator context</param>
        /// <param name="gb_err">error code</param>
        /// <param name="addr">address of where error occurred</param>
        [AOT.MonoPInvokeCallback(typeof(gb_error_delegate))]
        public static void gb_error_fn(ref gb_s gb, gb_error_e gb_err, uint16_t addr)
        {
	        //var priv = gb.direct.priv;
            string location = string.Empty;

            /* Record save file. */
            //write_cart_ram_file("recovery.sav", &priv->cart_ram, priv->save_size);

	        if(addr >= 0x4000 && addr < 0x8000)
	        {
		        uint32_t rom_addr = (uint32_t)addr * gb.selected_rom_bank;
                location = $" (bank {gb.selected_rom_bank} mode {gb.cart_mode_select}, file offset {rom_addr})";
            }

            uint8_t instr_byte = default; //__gb_read(gb, addr);

            Debug.Log($"Error: {gb_err_str[(int)gb_err]} at 0x{addr}{location} with instruction {instr_byte}.\n");

	        /* Free memory and then exit. */
	        //SDL_free(priv->cart_ram);
	        //SDL_free(priv->rom);
	        Application.Quit();
        }

        /// <summary>Transmit one byte.</summary>
        [AOT.MonoPInvokeCallback(typeof(gb_serial_tx_delegate))]
        public static void gb_serial_tx_fn(ref gb_s gb, uint8_t tx)
        {
        }

        /// <summary>Return the received byte.</summary>
        [AOT.MonoPInvokeCallback(typeof(gb_serial_rx_delegate))]
        public static gb_serial_rx_ret_e gb_serial_rx_fn(ref gb_s gb, ref uint8_t rx)
            => gb_serial_rx_ret_e.GB_SERIAL_RX_NO_CONNECTION;

        /// <summary>Read byte from boot ROM at given address.</summary>
        /// <param name="gb">emulator context</param>
        /// <param name="addr">address</param>
        [AOT.MonoPInvokeCallback(typeof(gb_bootrom_read_delegate))]
        public static uint8_t gb_bootrom_read_fn(ref gb_s gb, uint_fast16_t addr)
        {
            return gb.direct.Priv.bootrom.ReadByte(addr);
        }

        /// <summary>
        /// Draw line on screen.
        /// </summary>
        /// <param name="gb">emulator context</param>
        /// <param name="pixels">The 160 pixels to draw.
        /// Bits 1-0 are the colour to draw.
        /// Bits 5-4 are the palette, where:
        /// OBJ0 = 0b00,
        /// OBJ1 = 0b01,
        /// BG = 0b10
        /// Other bits are undefined.
        /// Bits 5-4 are only required by front-ends
        /// which want to use a different colour for
        /// different object palettes. This is what
        /// the Game Boy Color (CGB) does to DMG
        /// games.</param>
        /// <param name="line">Line to draw pixels on. This is
        /// guaranteed to be between 0-144 inclusive.</param>
        [AOT.MonoPInvokeCallback(typeof(lcd_draw_line_delegate))]
        public static void lcd_draw_line_fn(ref gb_s gb, ref uint8_t pixels, uint_fast8_t line)
        {
            var pixelsSpan = MemoryMarshal.CreateReadOnlySpan(ref pixels, LCD_WIDTH);
            var fb = gb.direct.Priv.screenBufferBytes.GetSubArray((int)(line * LCD_WIDTH), LCD_WIDTH);

            for (int x = 0; x < LCD_WIDTH; x++)
            {
                var pixel = 0b11 - (pixelsSpan[x] & 0b11);
                fb[x] = (byte)(pixel | (pixel << 2) | (pixel << 4) | (pixel << 6));
            }
        }
    }
}
