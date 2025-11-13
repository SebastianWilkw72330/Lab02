using System;

class Program
{
    static void Main(string[] args)
    {
        Student s = new Student("Jan", "Kowalski");

        s.DodajOcene(5);
        s.DodajOcene(4);
        s.DodajOcene(3);
        s.DodajOcene(6);

        s.WyswietlInformacje();

        Console.ReadLine();
    }
}
