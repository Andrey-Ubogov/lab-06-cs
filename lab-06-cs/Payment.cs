#nullable enable
using System;

namespace SmartHome
{
    // Аналог std::variant: sealed-иерархия abstract record + наследники.
    // switch по типу проверяет полноту на этапе компиляции (как std::visit).
    public abstract record Payment;
    public sealed record CashPayment(Watts Amount) : Payment;
    public sealed record CardPayment(Watts Amount, string LastDigits) : Payment;
    public sealed record DebtWaiver(string Reason) : Payment;

    public static class PaymentProcessor
    {
        // Обобщённого захвата в C# нет, но switch по типу — прямой аналог visit.
        public static void Process(Payment payment)
        {
            switch (payment)
            {
                case CashPayment cash:
                    Console.WriteLine($"  Наличными: {cash.Amount}");
                    break;
                case CardPayment card:
                    Console.WriteLine($"  Картой *{card.LastDigits}: {card.Amount}");
                    break;
                case DebtWaiver waiver:
                    Console.WriteLine($"  Списано: {waiver.Reason}");
                    break;
            }
        }
    }
}