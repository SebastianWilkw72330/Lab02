using System;

public class Licz
{
    private int value;

    public Licz(int value)
    {
        this.value = value;
    }

    public void Dodaj(int liczba)
    {
        value = value + liczba;
    }

    public void Odejmij(int liczba)
    {
        value = value - liczba;
    }

    public void Wyswietl()
    {
        Console.WriteLine("Wartość: " + value);
    }
}
