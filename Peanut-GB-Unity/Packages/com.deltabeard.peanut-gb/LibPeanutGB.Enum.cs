#nullable enable
#pragma warning disable IDE1006 // Naming Styles

namespace TCGE
{
    /// <summary>Errors that may occur during library initialisation.</summary>
    public enum gb_init_error_e
    {
        GB_INIT_NO_ERROR = 0,
        GB_INIT_CARTRIDGE_UNSUPPORTED,
        GB_INIT_INVALID_CHECKSUM,

        GB_INIT_INVALID_MAX
    }

    /// <summary>Return codes for serial receive function, mainly for clarity.</summary>
    public enum gb_serial_rx_ret_e
    {
        GB_SERIAL_RX_SUCCESS = 0,
        GB_SERIAL_RX_NO_CONNECTION = 1
    }

    /// <summary>Errors that may occur during emulation.</summary>
    public enum gb_error_e
    {
        GB_UNKNOWN_ERROR = 0,
        GB_INVALID_OPCODE = 1,
        GB_INVALID_READ = 2,
        GB_INVALID_WRITE = 3,

        /* GB_HALT_FOREVER is deprecated and will no longer be issued as an
         * error by Peanut-GB. */
        GB_HALT_FOREVER = 4,

        GB_INVALID_MAX = 5
    }

    [System.Flags]
    public enum joypad : byte
    {
        JOYPAD_A = 0x01,
        JOYPAD_B = 0x02,
        JOYPAD_SELECT = 0x04,
        JOYPAD_START = 0x08,
        JOYPAD_RIGHT = 0x10,
        JOYPAD_LEFT = 0x20,
        JOYPAD_UP = 0x40,
        JOYPAD_DOWN = 0x80,

        JOYPAD_DEFAULT = 0xFF,
    }
}
