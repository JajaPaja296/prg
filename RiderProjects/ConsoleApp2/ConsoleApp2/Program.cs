using System;

namespace Kalkulacka
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Vylepšená Kalkulačka ---");

            // Načtení prvního čísla
            Console.Write("Zadejte první číslo: ");
            if (!double.TryParse(Console.ReadLine(), out double cislo1))
            {
                Console.WriteLine("Chyba: Neplatné zadání čísla.");
                return;
            }

            // Načtení operátoru
            Console.Write("Zadejte operátor (+, -, *, /): ");
            string operace = Console.ReadLine();

            // Načtení druhého čísla
            Console.Write("Zadejte druhé číslo: ");
            if (!double.TryParse(Console.ReadLine(), out double cislo2))
            {
                Console.WriteLine("Chyba: Neplatné zadání čísla.");
                return;
            }

            double vysledek = 0;
            bool operaceProvedena = true;

            switch (operace)
            {
                case "+":
                    vysledek = cislo1 + cislo2;
                    break;
                case "-":
                    vysledek = cislo1 - cislo2;
                    break;
                case "*":
                    vysledek = cislo1 * cislo2;
                    break;
                case "/":
                    // KLÍČOVÁ KONTROLA: Dělení nulou
                    if (cislo2 == 0)
                    {
                        Console.WriteLine("Nepovolená operace: Dělení nulou!");
                        operaceProvedena = false; // Nastaví, že výsledek nebude vypsán
                    }
                    else
                    {
                        vysledek = cislo1 / cislo2;
                    }
                    break;
                default:
                    Console.WriteLine("Chyba: Neplatný operátor.");
                    operaceProvedena = false;
                    break;
            }

            if (operaceProvedena)
            {
                // Vypíše výsledek, pokud se operace provedla bez chyby
                Console.WriteLine($"Výsledek: {cislo1} {operace} {cislo2} = {vysledek}");
            }
        }
    }
}