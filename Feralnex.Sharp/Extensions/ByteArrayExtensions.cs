using CommunityToolkit.HighPerformance;
using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Extensions
{
    public static class ByteArrayExtensions
    {
        private static readonly bool IsLittleEndian = BitConverter.IsLittleEndian;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Insert<TType>(this byte[] destination, int index, TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(destination.Length - size))
                throw new IndexOutOfRangeException();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Insert<TType>(this byte[] destination, int index, TType value, bool bigEndian)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(destination.Length - size))
                throw new IndexOutOfRangeException();

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryInsert<TType>(this byte[] destination, int index, TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(destination.Length - size))
                return false;

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryInsert<TType>(this byte[] destination, int index, TType value, bool bigEndian)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(destination.Length - size))
                return false;

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DangerousInsert<TType>(this byte[] destination, int index, TType value)
            where TType : unmanaged
        {
            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DangerousInsert<TType>(this byte[] destination, int index, TType value, bool bigEndian)
            where TType : unmanaged
        {
            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType ToValue<TType>(this byte[] source, int index = 0)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(source.Length - size))
                throw new IndexOutOfRangeException();

            ref byte reference = ref source.DangerousGetReferenceAt(index);
            return Unsafe.ReadUnaligned<TType>(ref reference);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType ToValue<TType>(this byte[] source, int index, bool bigEndian)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(source.Length - size))
                throw new IndexOutOfRangeException();

            ref byte reference = ref source.DangerousGetReferenceAt(index);
            TType value = Unsafe.ReadUnaligned<TType>(ref reference);

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryToValue<TType>(this byte[] source, int index, out TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(source.Length - size))
            {
                value = default;
                return false;
            }

            ref byte reference = ref source.DangerousGetReferenceAt(index);
            value = Unsafe.ReadUnaligned<TType>(ref reference);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryToValue<TType>(this byte[] source, int index, bool bigEndian, out TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if ((uint)index > (uint)(source.Length - size))
            {
                value = default;
                return false;
            }

            ref byte reference = ref source.DangerousGetReferenceAt(index);
            value = Unsafe.ReadUnaligned<TType>(ref reference);

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType DangerousToValue<TType>(this byte[] source, int index = 0)
            where TType : unmanaged
        {
            ref byte reference = ref source.DangerousGetReferenceAt(index);
            return Unsafe.ReadUnaligned<TType>(ref reference);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType DangerousToValue<TType>(this byte[] source, int index, bool bigEndian)
            where TType : unmanaged
        {
            ref byte reference = ref source.DangerousGetReferenceAt(index);
            TType value = Unsafe.ReadUnaligned<TType>(ref reference);

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return value;
        }
    }
}
