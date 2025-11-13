using System;

class Program
{
    static void Main(string[] args)
    {
        int[] dane = { 1, 2, 3, 4, 5, 6 };

        Sumator s = new Sumator(dane);

        s.WypiszWszystkie();
        Console.WriteLine("Suma wszystkich: " + s.Suma());
        Console.WriteLine("Suma podzielnych przez 2: " + s.SumaPodziel2());
        Console.WriteLine("Liczba elementów: " + s.IleElementow());

        s.WypiszZakres(2, 4);

        Console.ReadLine();
    }
}
