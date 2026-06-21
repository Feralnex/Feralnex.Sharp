using System;

namespace Feralnex.Sharp
{
    public class Lazy<TValue>
    {
        private TValue? _value;

        protected Gate Gate { get; private set; }
        protected Func<TValue>? Factory { get; private set; }

        public TValue Value
        {
            get => Gate.Match(OnOpen, OnClosed);
            protected set => _value = value;
        }

        public Lazy(TValue value)
        {
            _value = value;

            Gate = Gate.Open;
            Factory = OnOpen;
        }

        public Lazy(Func<TValue> factory)
        {
            _value = default;

            Gate = Gate.Closed;
            Factory = factory;
        }

        protected TValue OnOpen()
            => _value!;

        protected virtual TValue OnClosed()
        {
            _value = Factory!();

            Gate = Gate.Open;

            return _value!;
        }
    }
}
