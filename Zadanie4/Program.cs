using System;

class Program
{
    static void Main(string[] args)
    {
        Licz a = new Licz(10);
        Licz b = new Licz(5);
        Licz c = new Licz(0);

        a.Dodaj(5);
        a.Odejmij(3);
        a.Wyswietl();

        b.Dodaj(10);
        b.Wyswietl();

        c.Odejmij(2);
        c.Wyswietl();

        Console.ReadLine();
    }
}
