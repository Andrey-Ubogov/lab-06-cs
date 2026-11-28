#nullable enable
using System.Collections.Generic;

namespace SmartHome
{
    public static class DeviceSearch
    {
        // Перегрузка: одно имя, разные типы второго параметра

        // поиск по названию
        public static BaseDevice? Find(IEnumerable<BaseDevice> devices, string name)
        {
            foreach (var device in devices)
            {
                if (device.Name == name)
                {
                    return device;
                }
            }
            return null;
        }

        // поиск по идентификатору
        public static BaseDevice? Find(IEnumerable<BaseDevice> devices, int id)
        {
            foreach (var device in devices)
            {
                if (device.Id == id)
                {
                    return device;
                }
            }
            return null;
        }
    }
}
