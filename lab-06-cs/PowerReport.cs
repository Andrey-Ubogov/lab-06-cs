namespace SmartHome
{
    // internal-класс: виден только внутри этой сборки.
    internal static class PowerReport
    {
        // Читает internal-свойство Watts.Value. В C++ для такого доступа к закрытому
        // полю нужен был friend; здесь доступ открыт всем классам сборки сразу.
        public static string Describe(Watts power) => $"Отчёт: потребление {power.Value} Вт";
    }
}
