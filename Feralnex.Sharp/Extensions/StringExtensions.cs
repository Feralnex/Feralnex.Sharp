using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Extensions
{
    public static class StringExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> AsBytes(this string value)
        {
            ReadOnlySpan<char> characters = value.AsSpan();
            ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(characters);

            return bytes;
        }
    }
}
