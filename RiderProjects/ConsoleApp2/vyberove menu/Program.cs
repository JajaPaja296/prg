using System;

namespace VyberoveMenu
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Bankovní Menu ---");
            Console.WriteLine("Vyberte si z menu:");
            Console.WriteLine("1. Vklad na účet");
            Console.WriteLine("2. Výběr z účtu");
            Console.WriteLine("3. Zobrazení zůstatku");
            Console.Write("\nZadejte číslo volby: ");
            
            if (!int.TryParse(Console.ReadLine(), out int volba))
            {
                Console.WriteLine("\nCHYBA: Neplatné zadání. Musíte zadat číslo.");
                return;
            }

            Console.WriteLine(); 
            
            switch (volba)
            {
                case 1:
                    Console.WriteLine("Vybrali jste: **Vklad na účet**. Pokračujte zadáním částky.");
                    break;
                case 2:
                    Console.WriteLine("Vybrali jste: **Výběr z účtu**. Budete si vybírat z účtu.");
                    break;
                case 3:
                    Console.WriteLine("Vybrali jste: **Zobrazení zůstatku**. Zobrazí se Vám aktuální zůstatek.");
                    break;
                default:
                    // Ošetření neplatné volby
                    Console.WriteLine($"CHYBA: Číslo {volba} není na seznamu voleb. Zadejte platnou volbu (1-3).");
                    break;
            }
        }
    }
}