#nullable enable
using System.Runtime.InteropServices;
using uint8_t = System.Byte;
using uint16_t = System.UInt16;
using uint32_t = System.UInt32;
using uint_fast8_t = System.UInt32;
using uint_fast16_t = System.UInt32;
using uint_fast32_t = System.UInt32;

namespace TCGE
{
    public static partial class LibPeanutGB
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate uint8_t gb_rom_read_delegate(ref gb_s gb, uint_fast32_t addr);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate uint8_t gb_cart_ram_read_delegate(ref gb_s gb, uint_fast32_t addr);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void gb_cart_ram_write_delegate(ref gb_s gb, uint_fast32_t addr, uint8_t val);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void gb_error_delegate(ref gb_s gb, gb_error_e _gb_err, uint16_t addr);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void gb_serial_tx_delegate(ref gb_s gb, uint8_t tx);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate gb_serial_rx_ret_e gb_serial_rx_delegate(ref gb_s gb, ref uint8_t rx);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate uint8_t gb_bootrom_read_delegate(ref gb_s gb, uint_fast16_t addr);
        
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate void lcd_draw_line_delegate(ref gb_s gb, ref uint8_t pixels, uint_fast8_t line);

#if WALNUT
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate uint16_t gb_rom_read16_delegate(ref gb_s gb, uint_fast32_t addr);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate uint32_t gb_rom_read32_delegate(ref gb_s gb, uint_fast32_t addr);

        public static readonly gb_rom_read16_delegate gb_rom_read16_cb = gb_rom_read16_fn;
        public static readonly gb_rom_read32_delegate gb_rom_read32_cb = gb_rom_read32_fn;
#endif // WALNUT

        public static readonly gb_rom_read_delegate gb_rom_read_cb = gb_rom_read_fn;
        public static readonly gb_cart_ram_read_delegate gb_cart_ram_read_cb = gb_cart_ram_read_fn;
        public static readonly gb_cart_ram_write_delegate gb_cart_ram_write_cb = gb_cart_ram_write_fn;
        public static readonly gb_error_delegate gb_error_cb = gb_error_fn;
        public static readonly gb_serial_tx_delegate gb_serial_tx_cb = gb_serial_tx_fn;
        public static readonly gb_serial_rx_delegate gb_serial_rx_cb = gb_serial_rx_fn;
        public static readonly gb_bootrom_read_delegate gb_bootrom_read_cb = gb_bootrom_read_fn;

        public static readonly lcd_draw_line_delegate lcd_draw_line_cb = lcd_draw_line_fn;
    }
}
