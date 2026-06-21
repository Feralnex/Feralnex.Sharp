using CommunityToolkit.HighPerformance;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Extensions
{
    public static class SpanOfBytesExtensions
    {
        private static readonly bool IsLittleEndian = BitConverter.IsLittleEndian;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Insert<TType>(this Span<byte> destination, int index, TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > destination.Length - size)
                throw new IndexOutOfRangeException();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Insert<TType>(this Span<byte> destination, int index, TType value, bool bigEndian)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > destination.Length - size)
                throw new IndexOutOfRangeException();

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryInsert<TType>(this Span<byte> destination, int index, TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > destination.Length - size)
                return false;

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryInsert<TType>(this Span<byte> destination, int index, TType value, bool bigEndian)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > destination.Length - size)
                return false;

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DangerousInsert<TType>(this Span<byte> destination, int index, TType value)
            where TType : unmanaged
        {
            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DangerousInsert<TType>(this Span<byte> destination, int index, TType value, bool bigEndian)
            where TType : unmanaged
        {
            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            ref byte reference = ref destination.DangerousGetReferenceAt(index);
            Unsafe.WriteUnaligned(ref reference, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType ToValue<TType>(this Span<byte> source, int index = 0)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
                throw new IndexOutOfRangeException();

            ref byte reference = ref MemoryMarshal.GetReference(source);
            return Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType ToValue<TType>(this ReadOnlySpan<byte> source, int index = 0)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
                throw new IndexOutOfRangeException();

            ref byte reference = ref MemoryMarshal.GetReference(source);
            return Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType ToValue<TType>(this Span<byte> source, int index, bool bigEndian)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
                throw new IndexOutOfRangeException();

            ref byte reference = ref MemoryMarshal.GetReference(source);
            TType value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType ToValue<TType>(this ReadOnlySpan<byte> source, int index, bool bigEndian)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
                throw new IndexOutOfRangeException();

            ref byte reference = ref MemoryMarshal.GetReference(source);
            TType value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryToValue<TType>(this Span<byte> source, int index, out TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
            {
                value = default;
                return false;
            }

            ref byte reference = ref MemoryMarshal.GetReference(source);
            value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryToValue<TType>(this ReadOnlySpan<byte> source, int index, out TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
            {
                value = default;
                return false;
            }

            ref byte reference = ref MemoryMarshal.GetReference(source);
            value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryToValue<TType>(this Span<byte> source, int index, bool bigEndian, out TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
            {
                value = default;
                return false;
            }

            ref byte reference = ref MemoryMarshal.GetReference(source);
            value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryToValue<TType>(this ReadOnlySpan<byte> source, int index, bool bigEndian, out TType value)
            where TType : unmanaged
        {
            int size = TypeCache<TType>.Size;
            if (index > source.Length - size)
            {
                value = default;
                return false;
            }

            ref byte reference = ref MemoryMarshal.GetReference(source);
            value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType DangerousToValue<TType>(this Span<byte> source, int index = 0)
            where TType : unmanaged
        {
            ref byte reference = ref MemoryMarshal.GetReference(source);
            return Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType DangerousToValue<TType>(this ReadOnlySpan<byte> source, int index = 0)
            where TType : unmanaged
        {
            ref byte reference = ref MemoryMarshal.GetReference(source);
            return Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType DangerousToValue<TType>(this Span<byte> source, int index, bool bigEndian)
            where TType : unmanaged
        {
            ref byte reference = ref MemoryMarshal.GetReference(source);
            TType value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType DangerousToValue<TType>(this ReadOnlySpan<byte> source, int index, bool bigEndian)
            where TType : unmanaged
        {
            ref byte reference = ref MemoryMarshal.GetReference(source);
            TType value = Unsafe.ReadUnaligned<TType>(ref Unsafe.Add(ref reference, index));

            if (bigEndian == IsLittleEndian)
                value = value.Reverse();

            return value;
        }
    }
}
