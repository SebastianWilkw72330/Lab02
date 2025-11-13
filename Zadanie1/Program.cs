using System;

class Program
{
    static void Main(string[] args)
    {
        Osoba osoba1 = new Osoba("Jan", "Kowalski", 30);
        osoba1.WyswietlInformacje();

        Console.WriteLine();

        Osoba osoba2 = new Osoba("A", "X", -5);
        osoba2.WyswietlInformacje();

        Console.ReadLine();
    }
}
