using System;

public interface IPayment
{
    void ValidatePaymentDetails();
    void ProcessPayment();
    string GetTransactionStatus();
}

public class CreditCardPayment : IPayment
{
    public void ValidatePaymentDetails()
    {
        Console.WriteLine("Проверка данных кредитной карты...");
    }

    public void ProcessPayment()
    {
        Console.WriteLine("Оплата кредитной картой выполнена.");
    }

    public string GetTransactionStatus()
    {
        return "Транзакция по кредитной карте успешна.";
    }
}

public class EWalletPayment : IPayment
{
    public void ValidatePaymentDetails()
    {
        Console.WriteLine("Проверка данных электронного кошелька...");
    }

    public void ProcessPayment()
    {
        Console.WriteLine("Оплата через электронный кошелек выполнена.");
    }

    public string GetTransactionStatus()
    {
        return "Транзакция через электронный кошелек успешна.";
    }
}

public class BankTransferPayment : IPayment
{
    public void ValidatePaymentDetails()
    {
        Console.WriteLine("Проверка банковских реквизитов...");
    }

    public void ProcessPayment()
    {
        Console.WriteLine("Банковский перевод выполнен.");
    }

    public string GetTransactionStatus()
    {
        return "Банковский перевод успешно завершен.";
    }
}

public class CryptoPayment : IPayment
{
    public void ValidatePaymentDetails()
    {
        Console.WriteLine("Проверка криптовалютного кошелька...");
    }

    public void ProcessPayment()
    {
        Console.WriteLine("Оплата криптовалютой выполнена.");
    }

    public string GetTransactionStatus()
    {
        return "Криптовалютная транзакция подтверждена.";
    }
}

public class PaymentFactory
{
    public static IPayment CreatePayment(string paymentType)
    {
        switch (paymentType.ToLower())
        {
            case "creditcard":
                return new CreditCardPayment();

            case "ewallet":
                return new EWalletPayment();

            case "banktransfer":
                return new BankTransferPayment();

            case "crypto":
                return new CryptoPayment();

            default:
                throw new ArgumentException("Неизвестный тип платежа.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите тип платежа:");
        Console.WriteLine("creditcard, ewallet, banktransfer, crypto");

        string paymentType = Console.ReadLine();

        try
        {
            IPayment payment = PaymentFactory.CreatePayment(paymentType);

            payment.ValidatePaymentDetails();
            payment.ProcessPayment();

            Console.WriteLine(payment.GetTransactionStatus());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}