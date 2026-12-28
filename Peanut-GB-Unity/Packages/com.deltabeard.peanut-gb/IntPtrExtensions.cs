using System;
using System.Runtime.InteropServices;

namespace TCGE
{
    public static class IntPtrExtensions
    {
        public static byte ReadByte(this IntPtr intPtr, int offset = 0)
            => intPtr == default ? default : Marshal.ReadByte(intPtr, offset);

        public static byte ReadByte(this IntPtr intPtr, uint offset)
            => intPtr.ReadByte((int)offset);

        public static void WriteByte(this IntPtr intPtr, byte value, int offset = 0)
        {
            if (intPtr != default)
            {
                Marshal.WriteByte(intPtr, offset, value);
            }
        }

        public static void WriteByte(this IntPtr intPtr, byte value, uint offset)
            => intPtr.WriteByte(value, (int)offset);

        public static void Free(this ref IntPtr intPtr)
        {
            if (intPtr != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(intPtr);
                intPtr = IntPtr.Zero;
            }
        }
    }
}
