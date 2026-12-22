#nullable enable
using System.Collections.Generic;
using System.Linq;

namespace SmartHome
{
    public class DeviceRegistry
    {
        private int _powerLimit = 20;
        private readonly List<BaseDevice> _devices = new();

        public void Add(BaseDevice d) => _devices.Add(d);
        public void SetPowerLimit(int v) => _powerLimit = v;

        // В C# лямбда в методе класса видит поля через this неявно —
        // аналог захвата [this] в C++.
        public int CountPowerful() => _devices.Count(d => d.Power > _powerLimit);
    }
}