
public class MojeKalkulacka
{
    // === 1. Funkce pro Aritmetiku (vrací int) ===

    public static int Secti(int a, int b)
    {
        return a + b;
    }

    public static int Odecti(int a, int b)
    {
        return a - b;
    }

    public static int Nasobeni(int a, int b)
    {
        return a * b;
    }

    public static int Deleni(int a, int b)
    {
        // Vrátí celočíselný výsledek (zbytek se ignoruje)
        return a / b;
    }


    // === 2. Hlavní Logika (Metoda Main) ===

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Jednoduchá Kalkulačka (+, -, *, /) ---");

        
        Console.Write("Zadejte první celé číslo: ");
        int cislo1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Zadejte operátor (+, -, *, nebo /): ");
        string operace = Console.ReadLine();

        Console.Write("Zadejte druhé celé číslo: ");
        int cislo2 = Convert.ToInt32(Console.ReadLine());
        int vysledek = 0;
        bool chyba = false;

        if (operace == "+")
        {
            vysledek = Secti(cislo1, cislo2);
        }
        else if (operace == "-")
        {
            vysledek = Odecti(cislo1, cislo2);
        }
        else if (operace == "*")
        {
            vysledek = Nasobeni(cislo1, cislo2);
        }
        else if (operace == "/")
        {
            if (cislo2 != 0)
            {
                vysledek = Deleni(cislo1, cislo2);
            }
            else
            {
                Console.WriteLine("\nCHYBA: Nelze dělit nulou!");
                chyba = true;
            }
        }
        else
        {
            Console.WriteLine("\nCHYBA: Neplatný operátor.");
            chyba = true;
        }

        // Zobrazení výsledku (pouze pokud nedošlo k chybě)
        if (!chyba)
        {
            Console.WriteLine($"\nVýsledek: {cislo1} {operace} {cislo2} = {vysledek}");
        }
    }
}