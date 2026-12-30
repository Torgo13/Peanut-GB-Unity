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

        public static Span<byte> AsSpan(this IntPtr buffer, int length)
            => new NativeArrayUnion(buffer, length).na.AsSpan();

        public static Span<T> AsSpan<T>(this IntPtr buffer, int length, int size) where T : struct
            => MemoryMarshal.Cast<byte, T>(buffer.AsSpan(length * size));

        [StructLayout(LayoutKind.Explicit)]
        private readonly struct NativeArrayUnion
        {
            private readonly struct NativeArrayAccess
            {
                public readonly IntPtr m_Buffer;
                public readonly int m_Length;
                public readonly int m_MinIndex;
                public readonly int m_MaxIndex;

                public NativeArrayAccess(IntPtr buffer, int length)
                {
                    UnityEngine.Assertions.Assert.AreNotEqual(IntPtr.Zero, buffer);
                    UnityEngine.Assertions.Assert.IsTrue(length > 0);

                    m_Buffer = buffer;
                    m_Length = length;
                    m_MinIndex = 0;
                    m_MaxIndex = length - 1;
                }
            }

            [FieldOffset(0)] public readonly Unity.Collections.NativeArray<byte> na;
            [FieldOffset(0)] private readonly NativeArrayAccess naa;

            public NativeArrayUnion(IntPtr buffer, int length)
            {
                na = default;
                naa = new NativeArrayAccess(buffer, length);
            }
        }
    }
}
