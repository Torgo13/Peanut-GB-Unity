#nullable enable
using System;
using Unity.Collections;
using size_t = System.IntPtr;

#pragma warning disable IDE1006 // Naming Styles

namespace TCGE
{
    public struct tm
    {
        public int tm_sec, tm_min, tm_hour, tm_mday, tm_mon, tm_year, tm_wday, tm_yday, tm_isdst;
    }

    public struct priv_t
    {
        /// <summary>Pointer to allocated memory holding GB file.</summary>
        public IntPtr rom;
        /// <summary>Pointer to allocated memory holding save file.</summary>
        public IntPtr cart_ram;
        /// <summary>Size of the cart_ram in bytes.</summary>
        public size_t save_size;
        /// <summary>Pointer to boot ROM binary if available.</summary>
        public IntPtr bootrom;

        public NativeArray<byte> screenBufferBytes;
    }
}
