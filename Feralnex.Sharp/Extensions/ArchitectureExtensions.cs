using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Extensions
{
    public static class ArchitectureExtensions
    {
        public static Gate IsProcess64Bit { get; }

        static ArchitectureExtensions()
        {
            IsProcess64Bit = Gate.Closed;

            if (RuntimeInformation.ProcessArchitecture.Is64Bit())
                IsProcess64Bit = Gate.Open;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Is64Bit(this Architecture architecture)
        {
            switch (architecture)
            {
                case Architecture.X64:
                case Architecture.Arm64:
                case Architecture.S390x:
                case Architecture.LoongArch64:
                case Architecture.Ppc64le:
                    return true;
                default:
                    return false;
            }
        }
    }
}
