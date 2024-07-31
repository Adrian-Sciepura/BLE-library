using System.Runtime.InteropServices;

namespace CppBLE.DataTypes.Numeric
{
    [StructLayout(LayoutKind.Sequential)]
    public struct UInt24
    {
        public byte Byte0;
        public byte Byte1;
        public byte Byte2;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Int24
    {
        public byte Byte0;
        public byte Byte1;
        public byte Byte2;
    }


    [StructLayout(LayoutKind.Explicit)]
    public struct UInt48
    {
        [FieldOffset(0)] public byte Byte0;
        [FieldOffset(1)] public byte Byte1;
        [FieldOffset(2)] public byte Byte2;
        [FieldOffset(3)] public byte Byte3;
        [FieldOffset(4)] public byte Byte4;
        [FieldOffset(5)] public byte Byte5;

        [FieldOffset(0)] public UInt16 UInt16_0;
        [FieldOffset(2)] public UInt16 UInt16_1;
        [FieldOffset(4)] public UInt16 UInt16_2;

        [FieldOffset(0)] public UInt24 UInt24_0;
        [FieldOffset(3)] public UInt24 UInt24_1;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct Int48
    {
        [FieldOffset(0)] public byte Byte0;
        [FieldOffset(1)] public byte Byte1;
        [FieldOffset(2)] public byte Byte2;
        [FieldOffset(3)] public byte Byte3;
        [FieldOffset(4)] public byte Byte4;
        [FieldOffset(5)] public byte Byte5;

        [FieldOffset(0)] public UInt16 UInt16_0;
        [FieldOffset(2)] public UInt16 UInt16_1;
        [FieldOffset(4)] public UInt16 UInt16_2;

        [FieldOffset(0)] public UInt24 UInt24_0;
        [FieldOffset(3)] public UInt24 UInt24_1;
    }
}
