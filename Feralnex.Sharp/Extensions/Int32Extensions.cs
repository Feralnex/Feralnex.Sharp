using System.Numerics;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Extensions
{
    public static class Int32Extensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetBucketValue(this int input)
        {
            if (input <= 0)
                return 0;

            // Check if input is already a power of two
            if ((input & (input - 1)) == 0)
                return input;

            // Use hardware-accelerated BitOperations
            int leadingZeros = BitOperations.LeadingZeroCount((uint)input);
            int nextPower = 1 << (32 - leadingZeros);

            return nextPower;
        }
    }
}
