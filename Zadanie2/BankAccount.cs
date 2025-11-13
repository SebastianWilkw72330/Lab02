using System;

public class BankAccount
{
    private decimal saldo;

    public string Wlasciciel { get; set; }

    public decimal Saldo
    {
        get { return saldo; }
    }

    public BankAccount(string wlasciciel, decimal saldoPoczatkowe)
    {
        Wlasciciel = wlasciciel;

        if (saldoPoczatkowe < 0)
        {
            Console.WriteLine("Saldo początkowe nie może być ujemne!");
            saldo = 0;
        }
        else
        {
            saldo = saldoPoczatkowe;
        }
    }

    public void Wplata(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Kwota wpłaty musi być dodatnia!");
            return;
        }

        saldo += kwota;
        Console.WriteLine($"Wpłacono: {kwota} zł");
    }

    public void Wyplata(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Kwota wypłaty musi być dodatnia!");
            return;
        }

        if (kwota > saldo)
        {
            Console.WriteLine("Brak wystarczających środków!");
            return;
        }

        saldo -= kwota;
        Console.WriteLine($"Wypłacono: {kwota} zł");
    }
}
