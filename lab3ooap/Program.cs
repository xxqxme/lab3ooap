using System;

abstract class Client
{
    public abstract void ShowInfo(string model, double price);
}

class FullPaymentClient : Client
{
    public override void ShowInfo(string model, double price)
    {
        Console.WriteLine("Тип клiєнта: Повна оплата");
        Console.WriteLine("Авто: " + model);
        Console.WriteLine("Цiна: " + price);
        Console.WriteLine("Страховка: Стандартна");
        Console.WriteLine("Гарантiя: 3 роки");
    }
}

class CreditClient : Client
{
    public override void ShowInfo(string model, double price)
    {
        double finalPrice = price * 1.1;
        Console.WriteLine("Тип клiєнта: Кредит");
        Console.WriteLine("Авто: " + model);
        Console.WriteLine("Цiна з вiдсотками: " + finalPrice);
        Console.WriteLine("Страховка: Повна");
        Console.WriteLine("Гарантiя: 5 рокiв");
    }
}

class InstallmentClient : Client
{
    public override void ShowInfo(string model, double price)
    {
        double finalPrice = price * 1.05;
        Console.WriteLine("Тип клiєнта: Розтермiнування");
        Console.WriteLine("Авто: " + model);
        Console.WriteLine("Цiна: " + finalPrice);
        Console.WriteLine("Страховка: Базова");
        Console.WriteLine("Гарантiя: 4 роки");
    }
}

abstract class ClientFactory
{
    public abstract Client CreateClient();
}

class FullPaymentFactory : ClientFactory
{
    public override Client CreateClient() => new FullPaymentClient();
}

class CreditFactory : ClientFactory
{
    public override Client CreateClient() => new CreditClient();
}

class InstallmentFactory : ClientFactory
{
    public override Client CreateClient() => new InstallmentClient();
}

class Program
{
    static void Main()
    {
        Console.WriteLine("1 - Повна оплата");
        Console.WriteLine("2 - Кредит");
        Console.WriteLine("3 - Розтермiнування");

        int choice = Convert.ToInt32(Console.ReadLine());

        Console.Write("Модель авто: ");
        string model = Console.ReadLine();

        Console.Write("Базова цiна: ");
        double price = Convert.ToDouble(Console.ReadLine());

        ClientFactory factory = null;

        if (choice == 1)
            factory = new FullPaymentFactory();
        else if (choice == 2)
            factory = new CreditFactory();
        else
            factory = new InstallmentFactory();

        Client client = factory.CreateClient();
        client.ShowInfo(model, price);

        Console.ReadKey();
    }
}