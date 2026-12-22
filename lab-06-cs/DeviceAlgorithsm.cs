#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartHome
{
    public static class DeviceAlgorithms
    {
        // find_if: первое устройство мощнее порога
        public static BaseDevice? FindFirstOverPower(IEnumerable<BaseDevice> devices, int limit)
            => devices.FirstOrDefault(d => d.Power > limit);

        // find: по имени (LINQ-аналог ручного цикла из DeviceSearch)
        public static BaseDevice? FindByName(IEnumerable<BaseDevice> devices, string name)
            => devices.FirstOrDefault(d => d.Name == name);

        // min/max_element: самое мощное устройство
        public static BaseDevice? MostPowerful(IEnumerable<BaseDevice> devices)
            => devices.MaxBy(d => d.Power);

        // copy_if / views::filter + transform: включЄнные устройства
        public static List<BaseDevice> CollectOnDevices(IEnumerable<BaseDevice> devices)
            => devices.Where(d => d.IsOn).ToList();

        // remove_if + erase: убрать сломанные (List.RemoveAll)
        public static void RemoveBroken(List<BaseDevice> devices)
            => devices.RemoveAll(d => d.IsBroken);

        // sort: по мощности по убыванию
        public static void SortByPowerDesc(List<BaseDevice> devices)
            => devices.Sort((a, b) => b.Power.CompareTo(a.Power));

        // any_of: есть ли сломанные
        public static bool HasBroken(IEnumerable<BaseDevice> devices)
            => devices.Any(d => d.IsBroken);

        // transform: мощности всех устройств в список Watts
        public static List<Watts> CollectPowers(IEnumerable<BaseDevice> devices)
            => devices.Select(d => new Watts(d.Power)).ToList();

        // views::filter + transform: имена включЄнных (лениво Ч LINQ тоже ленив)
        public static IEnumerable<string> OnDeviceNames(IEnumerable<BaseDevice> devices)
            => devices.Where(d => d.IsOn).Select(d => d.Name);
    }
}