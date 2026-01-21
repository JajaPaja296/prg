using System;

namespace SkolniZnamky
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Převod číselné známky na slovní ---");
            Console.Write("Zadejte školní známku (1-5): ");
            
            if (!int.TryParse(Console.ReadLine(), out int znamka))
            {
                Console.WriteLine("Chyba: Neplatné zadání čísla.");
                return;
            }

            Console.WriteLine($"\n--- Verze IF-ELSE ---");
            string hodnoceniIfElse = ZiskejHodnoceniIfElse(znamka);
            Console.WriteLine($"Známka {znamka}: \"{hodnoceniIfElse}\"");

            Console.WriteLine($"\n--- Verze SWITCH ---");
            string hodnoceniSwitch = ZiskejHodnoceniSwitch(znamka);
            Console.WriteLine($"Známka {znamka}: \"{hodnoceniSwitch}\"");
        }
        static string ZiskejHodnoceniIfElse(int znamka)
        {
            if (znamka == 1)
            {
                return "Výborně";
            }
            else if (znamka == 2)
            {
                return "Chvalitebně";
            }
            else if (znamka == 3)
            {
                return "Dobře";
            }
            else if (znamka == 4)
            {
                return "Dostatečně";
            }
            else if (znamka == 5)
            {
                return "Nedostatečně";
            }
            else
            {
                return "Neplatná známka";
            }
        }
        
        static string ZiskejHodnoceniSwitch(int znamka)
        {
            switch (znamka)
            {
                case 1:
                    return "Výborně";
                case 2:
                    return "Chvalitebně";
                case 3:
                    return "Dobře";
                case 4:
                    return "Dostatečně";
                case 5:
                    return "Nedostatečně";
                default:
                    return "Neplatná známka";
            }
        }
    }
}