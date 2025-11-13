using System;

public class Student
{
    private string imie;
    private string nazwisko;
    private int[] oceny;

    public string Imie
    {
        get { return imie; }
    }

    public string Nazwisko
    {
        get { return nazwisko; }
    }

    public double SredniaOcen
    {
        get
        {
            if (oceny == null || oceny.Length == 0)
            {
                return 0;
            }

            int suma = 0;
            for (int i = 0; i < oceny.Length; i++)
            {
                suma += oceny[i];
            }

            return (double)suma / oceny.Length;
        }
    }

    public Student(string imie, string nazwisko)
    {
        this.imie = imie;
        this.nazwisko = nazwisko;
        this.oceny = new int[0];
    }

    public void DodajOcene(int ocena)
    {
        if (ocena < 1 || ocena > 6)
        {
            Console.WriteLine("Nieprawidłowa ocena! Dozwolone 1–6.");
            return;
        }

        int nowyRozmiar = oceny.Length + 1;
        int[] noweOceny = new int[nowyRozmiar];

        for (int i = 0; i < oceny.Length; i++)
        {
            noweOceny[i] = oceny[i];
        }

        noweOceny[nowyRozmiar - 1] = ocena;
        oceny = noweOceny;
    }

    public void WyswietlInformacje()
    {
        Console.WriteLine("Student: " + Imie + " " + Nazwisko);

        Console.Write("Oceny: ");
        if (oceny.Length == 0)
        {
            Console.WriteLine("brak");
        }
        else
        {
            for (int i = 0; i < oceny.Length; i++)
            {
                Console.Write(oceny[i] + " ");
            }
            Console.WriteLine();
        }

        Console.WriteLine("Średnia ocen: " + SredniaOcen);
    }
}
