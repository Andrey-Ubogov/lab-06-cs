# Лабораторная работа №6. Статический полиморфизм

## Часть 2. C# (перегрузка, операторы, internal, обобщения)

## Тема проекта
**Симулятор умного дома.** Работа продолжает ЛР 5: иерархия `BaseDevice` →
`SmartLamp`, `SmartThermostat` и интерфейсы `IConnectable`, `IHeatingMode`
остаются без изменений (кроме одного добавленного `ToString()` в `BaseDevice`).
Это перенос части 1 (C++) на C# с учётом отличий языка.

---

## Что добавлено

### 1. Перегрузка методов — `DeviceSearch.cs`
Два метода `Find` с одним именем и разными параметрами:
- `Find(devices, string name)` — поиск устройства по названию;
- `Find(devices, int id)` — поиск устройства по идентификатору.

Работает так же, как в C++: версию выбирает компилятор по типам аргументов.

### 2. Перегрузка операторов — `Watts.cs`
`Watts` — мощность в ваттах, значимый тип (`readonly struct`):
- `+` и `*` (в обоих порядках: `Watts * int` и `int * Watts`);
- `+=` и `*=` отдельно не пишутся: C# строит их из `+` и `*`;
- `==` и `!=` перегружены **парой** поверх `Equals`; вместе с ними переопределён
  `GetHashCode` (иначе предупреждение компилятора и неверная работа в коллекциях);
- `<` и `>` перегружены парой поверх `CompareTo` (`IComparable<Watts>`);
- вывод — переопределённый `ToString()`.

### 3. Вывод и аналог friend
- Вместо `operator<<` в C# переопределяют `ToString()`: для `Watts` и для иерархии
  (`BaseDevice.ToString()` вызывает виртуальный `Describe()`).
- Дружественных функций в C# нет. Ближайший аналог — модификатор **`internal`**:
  свойство `Watts.Value` доступно всем классам сборки (проекта), в том числе
  `PowerReport` (`PowerReport.cs`), но недоступно снаружи сборки. Это шире, чем
  `friend`, который открывает закрытые члены одной функции или одному классу.

### 4. Обобщённый метод — `PowerMath.cs`
`LoadPercent<T>(T used, T capacity) where T : INumber<T>` — загрузка сети в
процентах. Ограничение `INumber<T>` — аналог концепта `Numeric` из C++
(требуется .NET 7 и новее). Запрещённые вызовы закомментированы в `Program.cs`.

### 5. Обобщённый класс — `NetworkGroup.cs`
`NetworkGroup<T> where T : IConnectable` — группа устройств с Wi-Fi:
- обычные члены: `Add`, `Count`, индексатор `this[int]`, `ConnectAll`,
  `DisconnectAll`, `ReleaseAll`;
- обобщённый метод: `TakeAll<U>(NetworkGroup<U> other) where U : T`.

Используется с двумя типами: `NetworkGroup<SmartLamp>` и
`NetworkGroup<IConnectable>`.

---

## Структура проекта

| Файл | Назначение |
|---|---|
| `Program.cs` | демонстрация всех пунктов |
| `BaseDevice.cs`, `SmartLamp.cs`, `SmartThermostat.cs` | иерархия устройств |
| `Interfaces.cs`, `HeatingModes.cs`, `Exceptions.cs` | интерфейсы, режимы, исключение |
| `Watts.cs` | значимый тип с операторами |
| `PowerReport.cs` | `internal`-класс, читающий `internal`-свойство `Watts.Value` |
| `DeviceSearch.cs` | перегруженные `Find` |
| `PowerMath.cs` | обобщённый метод `LoadPercent` |
| `NetworkGroup.cs` | обобщённый класс |

---

## Сборка и запуск

Требуется **.NET 7 SDK или новее** (`INumber<T>` появился в .NET 7).
В файле `.csproj` должен быть `<TargetFramework>net7.0</TargetFramework>` или новее.

Из папки проекта:
```
dotnet build
dotnet run
```

В Visual Studio: открыть решение, собрать (`Ctrl+Shift+B`) и запустить (`Ctrl+F5`).
