#nullable enable
using System;

namespace SmartHome
{
    // Мощность в ваттах. struct — значимый тип: копируется целиком (как Watts в C++).
    public readonly struct Watts : IEquatable<Watts>, IComparable<Watts>
    {
        // internal: видно всем классам этой сборки (проекта), снаружи — нет.
        // Это ближайший аналог friend из C++ (см. PowerReport.cs).
        internal long Value { get; }

        public Watts(long value) => Value = value;

        // Арифметика. += и *= отдельно писать не нужно: C# сам строит их из + и *.
        public static Watts operator +(Watts left, Watts right) => new(left.Value + right.Value);
        public static Watts operator *(Watts power, int count) => new(power.Value * count);
        public static Watts operator *(int count, Watts power) => power * count;

        // == и != перегружаются только парой и поверх Equals
        public static bool operator ==(Watts left, Watts right) => left.Equals(right);
        public static bool operator !=(Watts left, Watts right) => !left.Equals(right);

        // < и > тоже только парой, поверх CompareTo
        public static bool operator <(Watts left, Watts right) => left.CompareTo(right) < 0;
        public static bool operator >(Watts left, Watts right) => left.CompareTo(right) > 0;

        public bool Equals(Watts other) => Value == other.Value;
        public override bool Equals(object? obj) => obj is Watts other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();

        public int CompareTo(Watts other) => Value.CompareTo(other.Value);

        // Вывод: в C# вместо operator<< переопределяют ToString()
        public override string ToString() => $"{Value} Вт";
    }
    public static class WattsExtensions
    {
        public static Watts TotalPower(ReadOnlySpan<Watts> amounts)
        {
            var sum = new Watts(0);
            foreach (var w in amounts) sum += w;
            return sum;
        }
    }
}
