using System;
using System.Numerics;

namespace SmartHome
{
    public static class PowerMath
    {
        // Загрузка сети в процентах. Ограничение where T : INumber<T> —
        // аналог концепта Numeric из C++ (нужен .NET 7 и новее).
        public static double LoadPercent<T>(T used, T capacity) where T : INumber<T>
        {
            if (capacity == T.Zero)
            {
                throw new ArgumentException("capacity == 0", nameof(capacity));
            }
            return 100.0 * double.CreateChecked(used) / double.CreateChecked(capacity);
        }
    }
}
