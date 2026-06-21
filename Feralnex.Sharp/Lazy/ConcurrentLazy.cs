using System;
using System.Threading;

namespace Feralnex.Sharp
{
    public class ConcurrentLazy<TValue> : Lazy<TValue>
    {
        private volatile int _guard;

        public ConcurrentLazy(TValue value) : base(value) { }

        public ConcurrentLazy(Func<TValue> factory) : base(factory) { }

        protected override TValue OnClosed()
        {
            SpinWait spinner = default;

            while (Interlocked.CompareExchange(ref _guard, -1, 0) != 0)
                spinner.SpinOnce();

            if (Gate == Gate.Open)
                return Value;

            TValue value = base.OnClosed();

            Interlocked.Increment(ref _guard);

            return value;
        }
    }
}
