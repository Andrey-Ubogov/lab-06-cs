#nullable enable
using System;

namespace SmartHome
{
    public class FineCalculator
    {
        private Func<int, Watts> _policy;

        public FineCalculator(Func<int, Watts> policy) => _policy = policy;

        public void SetPolicy(Func<int, Watts> policy) => _policy = policy;

        public Watts FineFor(int days) => _policy(days);
    }
}