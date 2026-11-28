using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("========== ЛР 6. Часть 2: C# ==========");

            // Набор устройств для демонстрации
            var devices = new List<BaseDevice>
            {
                new SmartLamp("Лампа в коридоре", 10, "Гостиная"),
                new SmartThermostat("Термостат кухни", 15, "Гостиная", new ComfortMode()),
                new SmartLamp("Лампа на кухне", 12, "Гостиная", 60)
            };

            // 1. Перегрузка методов: Find по названию и по идентификатору
            Console.WriteLine("\n--- 1. Перегрузка методов (Find) ---");
            var byName = DeviceSearch.Find(devices, "Термостат кухни");   // версия со строкой
            if (byName != null)
            {
                Console.WriteLine($"Найден по названию: {byName.Name}");
            }
            int firstId = devices[0].Id;
            var byId = DeviceSearch.Find(devices, firstId);               // версия с числом
            if (byId != null)
            {
                Console.WriteLine($"Найден по номеру {firstId}: {byId.Name}");
            }
            if (DeviceSearch.Find(devices, "Несуществующее") == null)
            {
                Console.WriteLine("Устройство 'Несуществующее' не найдено.");
            }

            // 2. Перегрузка операторов: Watts
            Console.WriteLine("\n--- 2. Перегрузка операторов (Watts) ---");
            var total = new Watts(0);
            int usedWatts = 0;
            foreach (var device in devices)
            {
                total += new Watts(device.Power);   // += строится из перегруженного +
                usedWatts += device.Power;
            }
            var lampPower = new Watts(10);
            var thermostatPower = new Watts(15);
            Console.WriteLine($"Суммарная мощность всех устройств: {total}");
            Console.WriteLine($"Лампа + термостат: {lampPower + thermostatPower}");
            Console.WriteLine($"3 лампы (Watts * int): {lampPower * 3}");
            Console.WriteLine($"3 лампы (int * Watts): {3 * lampPower}");
            Console.WriteLine($"Лампа слабее термостата (<): {lampPower < thermostatPower}");
            Console.WriteLine($"Лампа == 10 Вт: {lampPower == new Watts(10)}");
            Console.WriteLine($"Лампа != 10 Вт: {lampPower != new Watts(10)}");
            Console.WriteLine($"Equals и GetHashCode согласованы: {lampPower.Equals(new Watts(10)) && lampPower.GetHashCode() == new Watts(10).GetHashCode()}");

            // 3. Вывод (ToString) и доступ internal вместо friend
            Console.WriteLine("\n--- 3. ToString для иерархии и internal ---");
            foreach (var device in devices)
            {
                Console.WriteLine(device);   // вызывается ToString(), внутри — виртуальный Describe()
            }
            Console.WriteLine(PowerReport.Describe(total));   // читает internal Watts.Value

            // 4. Обобщённый метод с ограничением INumber<T>
            Console.WriteLine("\n--- 4. Обобщённый метод (LoadPercent) ---");
            Console.WriteLine($"Загрузка сети (int, {usedWatts} из 3000 Вт): {PowerMath.LoadPercent(usedWatts, 3000):F2}%");
            Console.WriteLine($"Загрузка сети (double, 12.5 из 3000.0 Вт): {PowerMath.LoadPercent(12.5, 3000.0):F2}%");
            // Недопустимые типы (не компилируются, сообщение компилятора — в отчёте):
            // PowerMath.LoadPercent("450", "3000");
            // PowerMath.LoadPercent(new Watts(450), new Watts(3000));

            // 5. Обобщённый класс NetworkGroup<T>
            Console.WriteLine("\n--- 5. Обобщённый класс (NetworkGroup) ---");
            var lamps = new NetworkGroup<SmartLamp>("Лампы");
            lamps.Add(new SmartLamp("Лампа 2", 8, "Гостиная", 40));
            lamps.Add(new SmartLamp("Лампа 3", 8, "Гостиная"));
            Console.WriteLine($"Яркость первой лампы: {lamps[0].Brightness}%");   // lamps[0] — SmartLamp, без приведения
            lamps.ConnectAll();

            var network = new NetworkGroup<IConnectable>("Домашняя сеть");
            network.TakeAll(lamps);   // U = SmartLamp: лампа — тоже IConnectable
            Console.WriteLine($"В домашней сети: {network.Count}, в группе ламп: {lamps.Count}");
            network.DisconnectAll();
            // Не компилируются:
            // lamps.TakeAll(network);                              // в сети могут быть не только лампы
            // var bad = new NetworkGroup<SmartThermostat>("x");    // термостат не реализует IConnectable

            Console.WriteLine("\n========== КОНЕЦ ==========");
        }
    }
}
