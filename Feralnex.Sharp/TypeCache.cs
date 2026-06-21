using System.Runtime.CompilerServices;
namespace Feralnex.Sharp
{
    public static class TypeCache<TType> where TType : unmanaged
    {
        public static readonly int Size = Unsafe.SizeOf<TType>();
    }
}
