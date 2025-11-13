using System;

public class Osoba
{
    private string imie;
    private string nazwisko;
    private int wiek;

    public string Imie
    {
        get { return imie; }
        set
        {
            if (value.Length < 2)
            {
                Console.WriteLine("Imię musi mieć co najmniej 2 znaki!");
            }
            else
            {
                imie = value;
            }
        }
    }

    public string Nazwisko
    {
        get { return nazwisko; }
        set
        {
            if (value.Length < 2)
            {
                Console.WriteLine("Nazwisko musi mieć co najmniej 2 znaki!");
            }
            else
            {
                nazwisko = value;
            }
        }
    }

    public int Wiek
    {
        get { return wiek; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Wiek musi być liczbą dodatnią!");
            }
            else
            {
                wiek = value;
            }
        }
    }

    public Osoba(string imie, string nazwisko, int wiek)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
    }

    public void WyswietlInformacje()
    {
        Console.WriteLine("Imię: " + Imie);
        Console.WriteLine("Nazwisko: " + Nazwisko);
        Console.WriteLine("Wiek: " + Wiek);
    }
}
