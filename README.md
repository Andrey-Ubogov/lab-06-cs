# Лабораторная работа №7. Контейнеры, алгоритмы и лямбда-функции

## Часть 2. C# (коллекции, LINQ, Span, record + switch, Func в поле)

## Тема проекта
**Симулятор умного дома.** Работа продолжает ЛР 6: иерархия `BaseDevice` →
`SmartLamp`, `SmartThermostat`, интерфейсы `IConnectable`, `IHeatingMode` и
значимый тип `Watts` остаются без изменений. Здесь хранение объектов переведено
на стандартные коллекции .NET, ручные циклы заменены LINQ, а поведение
передаётся лямбда-выражениями.

---

## Что добавлено

### 1. Коллекции

| Коллекция | Что хранит | Почему выбрана |
|---|---|---|
| `T[]` (`Watts[]`) | тариф по категориям устройств | размер известен при компиляции, доступ по индексу O(1) |
| `List<BaseDevice>` | весь фонд устройств (`devices`) | доступ по индексу и `Add` в конец — O(1); выбор по умолчанию |
| `LinkedList<string>` | очередь устройств на обслуживание | частые вставка/удаление в середине, ссылки на узлы не «съезжают» |
| `SortedDictionary<string, Watts>` | потребление по имени устройства | поиск/вставка по ключу O(log n), обход по порядку ключей |
| `Span<T>` / `ReadOnlySpan<T>` | параметр `TotalPower` | «окно» на чужие элементы подряд, ничего не копирует |

Объекты базового и производного классов хранятся в `List<BaseDevice>` как ссылки:
владеет ими сборщик мусора, `new`/`delete` не используются (в C# `new` — только
для создания, освобождение автоматическое).

### 2. Алгоритмы — `DeviceAlgorithms.cs`

| LINQ / метод | Аналог в C++ | Что делает в проекте |
|---|---|---|
| `FirstOrDefault` | `find_if` / `find` | `FindFirstOverPower` — первое устройство мощнее порога; `FindByName` — поиск по имени |
| `MaxBy` | `max_element` | `MostPowerful` — самое мощное устройство |
| `Where(...).ToList()` | `copy_if` / `views::filter` | `CollectOnDevices` — подборка включённых устройств |
| `RemoveAll` | `remove_if` + `erase` | `RemoveBroken` — удаление сломанных устройств |
| `Sort` | `sort` | `SortByPowerDesc` — сортировка по мощности по убыванию |
| `Any` | `any_of` | `HasBroken` — есть ли сломанные устройства |
| `Select(...).ToList()` | `transform` | `CollectPowers` — мощности всех устройств в `List<Watts>` |
| `Where(...).Select(...)` | `views::filter` + `views::transform` | `OnDeviceNames` — имена включённых устройств (лениво) |

LINQ-запросы ленивы, как `std::views`: строка с `Where`/`Select` ничего не
вычисляет до обхода. `ToList()` материализует результат.

### 3. Аналог `std::variant` — `Payment.cs`

В C# нет `std::variant`, но есть `abstract record` + `switch` по типу:

```csharp
public abstract record Payment;
public sealed record CashPayment(Watts Amount) : Payment;
public sealed record CardPayment(Watts Amount, string LastDigits) : Payment;
public sealed record DebtWaiver(string Reason) : Payment;
```

Обработка — `switch` с проверкой полноты на этапе компиляции (компилятор
предупредит, если забыть вариант):

```csharp
switch (payment)
{
    case CashPayment cash:    Console.WriteLine($"  Наличными: {cash.Amount}"); break;
    case CardPayment card:    Console.WriteLine($"  Картой *{card.LastDigits}: {card.Amount}"); break;
    case DebtWaiver waiver:   Console.WriteLine($"  Списано: {waiver.Reason}"); break;
}
```

### 4. Лямбда-выражения

Условия поиска, фильтрации, удаления, правила сравнения при сортировке и
преобразования передаются в LINQ-методы лямбда-выражениями (см.
`DeviceAlgorithms.cs`).

### 5. Захват переменных

В C# лямбда захватывает **саму переменную**, а не её копию — как `[&limit]`
в C++. Переменная меняется после создания лямбды, и лямбда видит новое значение:

```csharp
int limit = 10;
Func<int, bool> byCapture = power => power > limit;
limit = 30;
Console.WriteLine(byCapture(25));   // False: 25 > 30 — лямбда видит limit = 30
```

В Java наоборот — лямбда захватывает только effectively final переменные, и
изменить такую переменную после создания лямбды нельзя. В этом и разница
между языками.

Захват `this` в методе класса — неявный: лямбда в `DeviceRegistry.CountPowerful`
видит поле `_powerLimit` через `this` без явного `[this]`, как в C++.

### 6. `Func<T,TResult>` в поле — `FineCalculator.cs`

Правило штрафа хранится в поле `Func<int, Watts> _policy` и задаётся лямбдой.
Поведение заменяется методом `SetPolicy`:

```csharp
var calc = new FineCalculator(days => new Watts(10 * days));
Console.WriteLine(calc.FineFor(12));        // 120 Вт
calc.SetPolicy(days => new Watts(5 * days));
Console.WriteLine(calc.FineFor(12));        // 60 Вт
```

По сравнению с объектом поведения `IHeatingMode` из ЛР 5: новое правило — новая
лямбда (проще), но нет имени правила в коде и на диаграмме классов, и неудобно,
если у правила несколько связанных операций.

### 7. Обобщённых лямбд нет

В C# нет лямбд с параметром `auto` (как в C++). Их заменяют:
- обобщённым методом (`LoadPercent<T>` в `PowerMath.cs`);
- `switch` по типу (`PaymentProcessor.Process` в `Payment.cs`).

В отчёте это надо пояснить: в C++ обобщённая лямбда — это лямбда с `auto`, в
C# — либо generic-метод, либо `switch` по типу записи.

---

## Структура проекта

| Файл | Назначение |
|---|---|
| `Program.cs` | демонстрация всех пунктов ЛР 6 и ЛР 7 |
| `BaseDevice.cs`, `SmartLamp.cs`, `SmartThermostat.cs` | иерархия устройств |
| `Interfaces.cs`, `HeatingModes.cs`, `Exceptions.cs` | интерфейсы, режимы, исключение |
| `Watts.cs` | значимый тип с операторами + `TotalPower(ReadOnlySpan<Watts>)` |
| `PowerReport.cs` | `internal`-класс, читающий `internal`-свойство `Watts.Value` |
| `DeviceSearch.cs` | перегруженные `Find` (ЛР 6) |
| `PowerMath.cs` | обобщённый метод `LoadPercent` (ЛР 6) |
| `NetworkGroup.cs` | обобщённый класс (ЛР 6) |
| `DeviceAlgorithms.cs` | LINQ-аналоги алгоритмов ЛР 7 |
| `Payment.cs` | `abstract record` + `switch` (аналог `variant`) |
| `FineCalculator.cs` | `Func` в поле (аналог `std::function`) |
| `DeviceRegistry.cs` | захват `this` в методе класса |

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
```