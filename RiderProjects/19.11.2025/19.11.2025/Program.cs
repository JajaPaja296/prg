using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputFile = "zaci.txt";
        string outputFile = "vysledky.txt";
 // Kontrola existence souboru
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Chyba: Soubor '{inputFile}' neexistuje!");
            return;
        }
        
        int celkovyVek = 0;
        int pocetZaku = 0;
        
        // Čtení souboru
        try
        {
            using (StreamReader reader = new StreamReader(inputFile))
            {
                string radek;
                while ((radek = reader.ReadLine()) != null)
                {
                    // Rozdělení řádku
                    string[] data = radek.Split(';');
                    
                    if (data.Length >= 3)
                    {
                        string jmeno = data[0].Trim();
                        string prijmeni = data[1].Trim();
                        string vekString = data[2].Trim();
                        
                        // Výpis jména a příjmení
                        Console.WriteLine($"{jmeno} {prijmeni}");
                        
                        // Převod věku na číslo
                        if (int.TryParse(vekString, out int vek))
                        {
                            celkovyVek += vek;
                            pocetZaku++;
                        }
                        else
                        {
                            Console.WriteLine($"Chyba: Věk '{vekString}' není platné číslo!");
                        }
                    }
                }
            }
            
            // Výpočet průměrného věku
            double prumernyVek = pocetZaku > 0 ? (double)celkovyVek / pocetZaku : 0;
            
            // Výpis výsledků do konzole
            Console.WriteLine("\n--- VÝSLEDKY ---");
            Console.WriteLine($"Celkový věk: {celkovyVek}");
            Console.WriteLine($"Počet žáků: {pocetZaku}");
            Console.WriteLine($"Průměrný věk: {prumernyVek:F2}");
            
            // Zápis do výstupního souboru
            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                writer.WriteLine($"Celkový věk: {celkovyVek}");
                writer.WriteLine($"Počet žáků: {pocetZaku}");
                writer.WriteLine($"Průměrný věk: {prumernyVek:F2}");
            }
            
            Console.WriteLine($"\nVýsledky byly uloženy do souboru '{outputFile}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Chyba při čtení souboru: {ex.Message}");
        }
    }
}