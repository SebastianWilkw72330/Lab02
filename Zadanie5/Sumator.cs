using System;

public class Sumator
{
    private int[] liczby;

    public Sumator(int[] liczby)
    {
        this.liczby = liczby;
    }

    public int Suma()
    {
        int suma = 0;
        for (int i = 0; i < liczby.Length; i++)
        {
            suma += liczby[i];
        }
        return suma;
    }

    public int SumaPodziel2()
    {
        int suma = 0;
        for (int i = 0; i < liczby.Length; i++)
        {
            if (liczby[i] % 2 == 0)
            {
                suma += liczby[i];
            }
        }
        return suma;
    }

    public int IleElementow()
    {
        return liczby.Length;
    }

    public void WypiszWszystkie()
    {
        Console.WriteLine("Elementy tablicy:");
        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }
        Console.WriteLine();
    }

    public void WypiszZakres(int lowIndex, int highIndex)
    {
        Console.WriteLine("Elementy w zakresie {0} - {1}:", lowIndex, highIndex);

        for (int i = 0; i < liczby.Length; i++)
        {
            if (i >= lowIndex && i <= highIndex)
            {
                Console.Write(liczby[i] + " ");
            }
        }

        Console.WriteLine();
    }
}
