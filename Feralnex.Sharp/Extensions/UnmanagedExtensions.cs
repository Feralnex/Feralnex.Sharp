using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Extensions
{
    public static class UnmanagedExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<byte> AsBytes<TType>(ref this TType value)
            where TType : unmanaged
        {
            return MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref value, 1));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<byte> AsBytes<TType>(ref this TType value, bool bigEndian, out TType originalValue)
            where TType : unmanaged
        {
            originalValue = value;

            Span<byte> bytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref value, 1));
            bool shouldReverse = bigEndian == BitConverter.IsLittleEndian;
            if (shouldReverse)
                bytes.Reverse();

            return bytes;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> AsReadOnlyBytes<TType>(ref this TType value, bool bigEndian, out TType originalValue)
            where TType : unmanaged
        {
            return value.AsBytes(bigEndian, out originalValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] ToBytes<TType>(ref this TType value)
            where TType : unmanaged
        {
            return value.AsBytes().ToArray();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] ToBytes<TType>(ref this TType value, bool bigEndian)
            where TType : unmanaged
        {
            Span<byte> bytes = value.AsBytes(bigEndian, out TType originalValue);
            byte[] encodedValue = bytes.ToArray();

            value = originalValue;

            return encodedValue;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType Reverse<TType>(this TType value) where TType : unmanaged
        {
            if (typeof(TType) == typeof(ushort))
            {
                ushort castedValue = Unsafe.As<TType, ushort>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<ushort, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(short))
            {
                short castedValue = Unsafe.As<TType, short>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<short, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(uint))
            {
                uint castedValue = Unsafe.As<TType, uint>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<uint, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(int))
            {
                int castedValue = Unsafe.As<TType, int>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<int, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(ulong))
            {
                ulong castedValue = Unsafe.As<TType, ulong>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<ulong, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(long))
            {
                long castedValue = Unsafe.As<TType, long>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<long, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(float))
            {
                uint castedValue = Unsafe.As<TType, uint>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<uint, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(double))
            {
                ulong castedValue = Unsafe.As<TType, ulong>(ref value);
                castedValue = BinaryPrimitives.ReverseEndianness(castedValue);

                return Unsafe.As<ulong, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(nint))
            {
                nint castedValue = Unsafe.As<TType, nint>(ref value);
                if (IntPtr.Size == 4)
                {
                    int toReverse = (int)castedValue;
                    toReverse = BinaryPrimitives.ReverseEndianness(toReverse);

                    castedValue = toReverse;
                }
                else
                {
                    long toReverse = castedValue;
                    toReverse = BinaryPrimitives.ReverseEndianness(toReverse);

                    castedValue = (nint)toReverse;
                }

                return Unsafe.As<nint, TType>(ref castedValue);
            }
            if (typeof(TType) == typeof(nuint))
            {
                nuint castedValue = Unsafe.As<TType, nuint>(ref value);
                if (UIntPtr.Size == 4)
                {
                    uint toReverse = (uint)castedValue;
                    toReverse = BinaryPrimitives.ReverseEndianness(toReverse);

                    castedValue = toReverse;
                }
                else
                {
                    ulong toReverse = castedValue;
                    toReverse = BinaryPrimitives.ReverseEndianness(toReverse);

                    castedValue = (nuint)toReverse;
                }

                return Unsafe.As<nuint, TType>(ref castedValue);
            }

            Span<byte> bytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref value, 1));
            bytes.Reverse();

            return MemoryMarshal.Read<TType>(bytes);
        }
    }
}
