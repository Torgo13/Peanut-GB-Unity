//#define PEANUT_GB_12_COLOUR
#pragma warning disable IDE0047 // Remove unnecessary parentheses

namespace TCGE
{
    public static partial class LibPeanutGB
    {
        /** Internal source code. **/
        /* Interrupt masks */
        public const int VBLANK_INTR = 0x01;
        public const int LCDC_INTR = 0x02;
        public const int TIMER_INTR = 0x04;
        public const int SERIAL_INTR = 0x08;
        public const int CONTROL_INTR = 0x10;
        public const int ANY_INTR = 0x1F;

        /* Memory section sizes for DMG */
        public const int WRAM_SIZE = 0x2000;
        public const int VRAM_SIZE = 0x2000;
        public const int HRAM_IO_SIZE = 0x0100;
        public const int OAM_SIZE = 0x00A0;

        /* Memory addresses */
        public const int ROM_0_ADDR = 0x0000;
        public const int ROM_N_ADDR = 0x4000;
        public const int VRAM_ADDR = 0x8000;
        public const int CART_RAM_ADDR = 0xA000;
        public const int WRAM_0_ADDR = 0xC000;
        public const int WRAM_1_ADDR = 0xD000;
        public const int ECHO_ADDR = 0xE000;
        public const int OAM_ADDR = 0xFE00;
        public const int UNUSED_ADDR = 0xFEA0;
        public const int IO_ADDR = 0xFF00;
        public const int HRAM_ADDR = 0xFF80;
        public const int INTR_EN_ADDR = 0xFFFF;

        /* Cart section sizes */
        public const int ROM_BANK_SIZE = 0x4000;
        public const int WRAM_BANK_SIZE = 0x1000;
        public const int CRAM_BANK_SIZE = 0x2000;
        public const int VRAM_BANK_SIZE = 0x2000;

        /* DIV Register is incremented at rate of 16384Hz.
         * 4194304 / 16384 = 256 clock cycles for one increment. */
        public const int DIV_CYCLES = 256;

        /* Serial clock locked to 8192Hz on DMG.
         * 4194304 / (8192 / 8) = 4096 clock cycles for sending 1 byte. */
        public const int SERIAL_CYCLES = 4096;

        /* Calculating VSYNC. */
        public const double DMG_CLOCK_FREQ = 4194304.0;
        public const double SCREEN_REFRESH_CYCLES = 70224.0;
        public const double VERTICAL_SYNC = (DMG_CLOCK_FREQ / SCREEN_REFRESH_CYCLES);

        /* Real Time Clock is locked to 1Hz. */
        public const uint RTC_CYCLES = (uint)DMG_CLOCK_FREQ;

        /* SERIAL SC register masks. */
        public const int SERIAL_SC_TX_START = 0x80;
        public const int SERIAL_SC_CLOCK_SRC = 0x01;

        /* STAT register masks */
        public const int STAT_LYC_INTR = 0x40;
        public const int STAT_MODE_2_INTR = 0x20;
        public const int STAT_MODE_1_INTR = 0x10;
        public const int STAT_MODE_0_INTR = 0x08;
        public const int STAT_LYC_COINC = 0x04;
        public const int STAT_MODE = 0x03;
        public const int STAT_USER_BITS = 0xF8;

        /* LCDC control masks */
        public const int LCDC_ENABLE = 0x80;
        public const int LCDC_WINDOW_MAP = 0x40;
        public const int LCDC_WINDOW_ENABLE = 0x20;
        public const int LCDC_TILE_SELECT = 0x10;
        public const int LCDC_BG_MAP = 0x08;
        public const int LCDC_OBJ_SIZE = 0x04;
        public const int LCDC_OBJ_ENABLE = 0x02;
        public const int LCDC_BG_ENABLE = 0x01;

        /** LCD characteristics **/
        /* There are 154 scanlines. LY < 154. */
        public const int LCD_VERT_LINES = 154;
        public const int LCD_WIDTH = 160;
        public const int LCD_HEIGHT = 144;
        /* PPU cycles through modes every 456 cycles. */
        public const int LCD_LINE_CYCLES = 456;
        public const int LCD_MODE0_HBLANK_MAX_DRUATION = 204;
        public const int LCD_MODE0_HBLANK_MIN_DRUATION = 87;
        public const int LCD_MODE2_OAM_SCAN_DURATION = 80;
        public const int LCD_MODE3_LCD_DRAW_MIN_DURATION = 172;
        public const int LCD_MODE3_LCD_DRAW_MAX_DURATION = 289;
        public const int LCD_MODE1_VBLANK_DURATION = (LCD_LINE_CYCLES * (LCD_VERT_LINES - LCD_HEIGHT));
        public const int LCD_FRAME_CYCLES = (LCD_LINE_CYCLES * LCD_VERT_LINES);
        /* The following assumes that Hblank starts on cycle 0. */
        /* Mode 2 (OAM Scan) starts on cycle 204 (although this is dependent on the
         * duration of Mode 3 (LCD Draw). */
        public const int LCD_MODE_2_CYCLES = LCD_MODE0_HBLANK_MAX_DRUATION;
        /* Mode 3 starts on cycle 284. */
        public const int LCD_MODE_3_CYCLES = (LCD_MODE_2_CYCLES + LCD_MODE2_OAM_SCAN_DURATION);
        /* Mode 0 starts on cycle 376. */
        public const int LCD_MODE_0_CYCLES = (LCD_MODE_3_CYCLES + LCD_MODE3_LCD_DRAW_MIN_DURATION);

        public const int LCD_MODE2_OAM_SCAN_START = 0;
        public const int LCD_MODE2_OAM_SCAN_END = (LCD_MODE2_OAM_SCAN_DURATION);
        public const int LCD_MODE3_LCD_DRAW_END = (LCD_MODE2_OAM_SCAN_END + LCD_MODE3_LCD_DRAW_MIN_DURATION);
        public const int LCD_MODE0_HBLANK_END = (LCD_MODE3_LCD_DRAW_END + LCD_MODE0_HBLANK_MAX_DRUATION);

        /* VRAM Locations */
        public const int VRAM_TILES_1 = (0x8000 - VRAM_ADDR);
        public const int VRAM_TILES_2 = (0x8800 - VRAM_ADDR);
        public const int VRAM_BMAP_1 = (0x9800 - VRAM_ADDR);
        public const int VRAM_BMAP_2 = (0x9C00 - VRAM_ADDR);
        public const int VRAM_TILES_3 = (0x8000 - VRAM_ADDR + VRAM_BANK_SIZE);
        public const int VRAM_TILES_4 = (0x8800 - VRAM_ADDR + VRAM_BANK_SIZE);

        /* Interrupt jump addresses */
        public const int VBLANK_INTR_ADDR = 0x0040;
        public const int LCDC_INTR_ADDR = 0x0048;
        public const int TIMER_INTR_ADDR = 0x0050;
        public const int SERIAL_INTR_ADDR = 0x0058;
        public const int CONTROL_INTR_ADDR = 0x0060;

        /* SPRITE controls */
        public const int NUM_SPRITES = 0x28;
        public const int MAX_SPRITES_LINE = 0x0A;
        public const int OBJ_PRIORITY = 0x80;
        public const int OBJ_FLIP_Y = 0x40;
        public const int OBJ_FLIP_X = 0x20;
        public const int OBJ_PALETTE = 0x10;

        /* Joypad buttons */
        public const int JOYPAD_A = 0x01;
        public const int JOYPAD_B = 0x02;
        public const int JOYPAD_SELECT = 0x04;
        public const int JOYPAD_START = 0x08;
        public const int JOYPAD_RIGHT = 0x10;
        public const int JOYPAD_LEFT = 0x20;
        public const int JOYPAD_UP = 0x40;
        public const int JOYPAD_DOWN = 0x80;

        public const int ROM_HEADER_CHECKSUM_LOC = 0x014D;

#if ENABLE_LCD
        /* Bit mask for the shade of pixel to display */
        public const int LCD_COLOUR = 0x03;

#if PEANUT_GB_12_COLOUR
	    /**
	    * Bit mask for whether a pixel is OBJ0, OBJ1, or BG. Each may have a different
	    * palette when playing a DMG game on CGB.
	    */
        public const int LCD_PALETTE_OBJ =	0x10;
        public const int LCD_PALETTE_BG =	0x20;
	    /**
	    * Bit mask for the two bits listed above.
	    * LCD_PALETTE_ALL == 0b00 --> OBJ0
	    * LCD_PALETTE_ALL == 0b01 --> OBJ1
	    * LCD_PALETTE_ALL == 0b10 --> BG
	    * LCD_PALETTE_ALL == 0b11 --> NOT POSSIBLE
	    */
        public const int LCD_PALETTE_ALL = 0x30;
#endif // PEANUT_GB_12_COLOUR
#endif // ENABLE_LCD
    }
}
