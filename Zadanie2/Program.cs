using System;

class Program
{
    static void Main(string[] args)
    {
        BankAccount konto = new BankAccount("Jan Kowalski", 1000);

        konto.Wplata(500);
        konto.Wyplata(200);

        Console.WriteLine($"Saldo: {konto.Saldo}");
        Console.ReadLine();
    }
}
