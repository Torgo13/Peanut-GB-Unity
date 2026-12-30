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

    public struct priv_t : IDisposable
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

        #region IDisposable
        public void Dispose()
        {
            rom.Free();
            cart_ram.Free();
            save_size = default;
            bootrom.Free();

            screenBufferBytes = default;
        }
        #endregion // IDisposable
    }

    public struct Speed : IEquatable<Speed>
    {
        private sbyte speed;

        public static implicit operator double(Speed s)
        {
            const sbyte limit = 4;
            s.speed = Math.Clamp(s.speed, (sbyte)-limit, limit);

            return s.speed switch
            {
                0 => 1,
                > 0 => 1f / (1f + s.speed),
                _ => 1f - s.speed,
            };
        }

        public static Speed operator ++(Speed s) => new Speed { speed = (sbyte)(s.speed + 1), };
        public static Speed operator --(Speed s) => new Speed { speed = (sbyte)(s.speed - 1), };

        #region IEquatable
        public static bool operator ==(Speed s, Speed other) => s.Equals(other);
        public static bool operator !=(Speed s, Speed other) => !(s == other);
        public readonly bool Equals(Speed other) => speed == other.speed;
        public readonly override bool Equals(object? obj) => obj is Speed s && Equals(s);
        public readonly override int GetHashCode() => speed.GetHashCode();
        #endregion // IEquatable
    }
}
