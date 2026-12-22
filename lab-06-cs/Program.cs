using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using static SmartHome.WattsExtensions;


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

            // 6. Коллекции и LINQ (ЛР 7)
            Console.WriteLine("\n--- 6. Коллекции и LINQ (ЛР 7) ---");

            // включим пару устройств, чтобы Where был не пустой
            devices[0].TurnOn();
            devices[1].TurnOn();

            var firstOver = DeviceAlgorithms.FindFirstOverPower(devices, 11);
            Console.WriteLine($"Первое >11 Вт: {firstOver?.Name}");
            Console.WriteLine($"Самое мощное: {DeviceAlgorithms.MostPowerful(devices)?.Name}");

            DeviceAlgorithms.SortByPowerDesc(devices);
            Console.WriteLine("После сортировки по мощности (убыв.):");
            foreach (var d in devices) Console.WriteLine($"  {d.Name} ({d.Power} Вт)");

            Console.WriteLine("Включённые устройства (Where/Select):");
            foreach (var name in DeviceAlgorithms.OnDeviceNames(devices)) Console.WriteLine($"  {name}");

            var onDevices = DeviceAlgorithms.CollectOnDevices(devices);
            Console.WriteLine($"Включённых устройств (Where/ToList): {onDevices.Count}");
            foreach (var d in onDevices) Console.WriteLine($"  {d.Name}");

            devices[2].Break();   // сломать третье
            Console.WriteLine($"Есть сломанные? {DeviceAlgorithms.HasBroken(devices)}");
            DeviceAlgorithms.RemoveBroken(devices);
            Console.WriteLine($"После удаления сломанных: {devices.Count} устройств");

            var powers = DeviceAlgorithms.CollectPowers(devices);
            Console.WriteLine($"Сумма мощностей (Select + Span): {TotalPower(powers.ToArray())} Вт");

            // 7. record + switch (аналог std::variant + std::visit)
            Console.WriteLine("\n--- 7. record + switch (аналог variant) ---");
            var payments = new List<Payment>
            {
                new CashPayment(new Watts(120)),
                new CardPayment(new Watts(400), "4421"),
                new DebtWaiver("сотрудник"),
            };
            foreach (var p in payments) PaymentProcessor.Process(p);

            // 8. Func<T,TResult> в поле (аналог std::function)
            Console.WriteLine("\n--- 8. Func в поле (аналог std::function) ---");
            var calc = new FineCalculator(days => new Watts(10 * days));
            Console.WriteLine($"Штраф (10 ед/день, 12 дней): {calc.FineFor(12)}");
            calc.SetPolicy(days => new Watts(5 * days));
            Console.WriteLine($"Штраф (5 ед/день, 12 дней): {calc.FineFor(12)}");

            // 9. Захват переменных: в C# лямбда захватывает саму переменную
            Console.WriteLine("\n--- 9. Захват переменных ---");
            int limit = 10;
            Func<int, bool> byCapture = power => power > limit;   // захват переменной limit
            limit = 30;
            Console.WriteLine($"byCapture(25) = {byCapture(25)} (limit стал 30 — лямбда видит изменение)");

            // 10. Захват this в методе класса
            Console.WriteLine("\n--- 10. Захват this ---");
            var reg = new DeviceRegistry();
            reg.Add(new SmartLamp("Лампа рег.", 10, "Гостиная"));
            reg.Add(new SmartThermostat("Термостат рег.", 15, "Гостиная", new ComfortMode()));
            Console.WriteLine($"Мощных (>20) при пороге 20: {reg.CountPowerful()}");
            reg.SetPowerLimit(12);
            Console.WriteLine($"Мощных (>12) при пороге 12: {reg.CountPowerful()}");

            // 11. Span<T> (аналог std::span)
            Console.WriteLine("\n--- 11. Span<T> ---");
            Watts[] tariff = { new Watts(10), new Watts(15), new Watts(20) };
            Console.WriteLine($"Тариф (array): {TotalPower(tariff)}");
            Console.WriteLine($"Все мощности (List): {TotalPower(powers.ToArray())}");
            Console.WriteLine($"Первые 2 мощности (Span): {TotalPower(powers.ToArray().AsSpan(0, 2))}");

            // 12. LinkedList<T> (аналог std::list)
            Console.WriteLine("\n--- 12. LinkedList<T> ---");
            var serviceQueue = new LinkedList<string>(new[] { "Лампа в коридоре", "Термостат кухни", "Лампа на кухне" });
            serviceQueue.AddLast("Новое устройство");
            serviceQueue.AddAfter(serviceQueue.First!, "Срочное устройство");
            foreach (var name in serviceQueue) Console.WriteLine($"  {name}");
            serviceQueue.Remove("Термостат кухни");
            Console.WriteLine($"Осталось в очереди: {serviceQueue.Count}");

            // 13. SortedDictionary (аналог std::map)
            Console.WriteLine("\n--- 13. SortedDictionary ---");
            var powerByName = new SortedDictionary<string, Watts>();
            foreach (var d in devices)
                powerByName[d.Name] = powerByName.TryGetValue(d.Name, out var cur)
                    ? cur + new Watts(d.Power)
                    : new Watts(d.Power);
            foreach (var (name, power) in powerByName) Console.WriteLine($"  {name}: {power}");
            Console.WriteLine($"Есть 'Термостат кухни'? {powerByName.ContainsKey("Термостат кухни")}");

            Console.WriteLine("\n========== КОНЕЦ ==========");
        }
    }
}
