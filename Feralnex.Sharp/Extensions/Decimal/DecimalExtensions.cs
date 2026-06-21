using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Extensions
{
    public static partial class DecimalExtensions
    {
        public static int GetFlags(this decimal source)
            => Unsafe.As<decimal, UnsafeDecimal>(ref source).Flags;

        public static decimal SetFlags(ref this decimal source, int value)
            => Unsafe.As<decimal, UnsafeDecimal>(ref source).Flags = value;

        public static uint GetHi32(this decimal source)
            => Unsafe.As<decimal, UnsafeDecimal>(ref source).Hi32;

        public static decimal SetHi32(ref this decimal source, uint value)
            => Unsafe.As<decimal, UnsafeDecimal>(ref source).Hi32 = value;

        public static ulong GetLo64(this decimal source)
            => Unsafe.As<decimal, UnsafeDecimal>(ref source).Lo64;

        public static decimal SetLo64(ref this decimal source, ulong value)
            => Unsafe.As<decimal, UnsafeDecimal>(ref source).Lo64 = value;
    }
}
