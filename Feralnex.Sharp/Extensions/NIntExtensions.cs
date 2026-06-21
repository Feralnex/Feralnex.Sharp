using System;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Extensions
{
    public static class NIntExtensions
    {
        private delegate object CastHandler(nint ptr);

        private static readonly CastHandler _cast;

        static NIntExtensions()
        {
            DynamicMethod method = new DynamicMethod(nameof(_cast), typeof(object), [typeof(nint)], true);
            ILGenerator generator = method.GetILGenerator();
            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Ret);
            Delegate castHandler = method.CreateDelegate(typeof(CastHandler));

            _cast = Unsafe.As<CastHandler>(castHandler);
        }

        public static TType Cast<TType>(this nint pointer)
            where TType : class
        {
            return Unsafe.As<TType>(_cast(pointer));
        }
    }
}
