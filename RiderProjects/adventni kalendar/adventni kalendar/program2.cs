using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Kód pro Advent of Code 2024 Day 1 (Historian Hysteria)
// Řeší Part 1 (vzdálenost bez výměny) a Part 2 (minimální vzdálenost po jedné výměně).

string filename = "input.txt";

// --- KONTROLA A NAČÍTÁNÍ DAT ---

if (!File.Exists(filename))
{
    Console.WriteLine($"Chyba: Soubor '{filename}' nebyl nalezen. Ujistěte se, že je ve správném adresáři.");
    return;
}

string[] lines = File.ReadAllLines(filename);

// Seznamy pro levá a pravá čísla (v původním pořadí)
var originalA = new List<int>(); 
var originalB = new List<int>(); 

Console.WriteLine("--- 1. Fáze: Načítání Vstupu ---");

foreach (string line in lines)
{
    // Ošetření prázdných řádků a mezer
    string[] numStrings = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    if (numStrings.Length == 0) continue; 
    
    if (numStrings.Length != 2)
    {
        Console.WriteLine($"Chyba: Řádek '{line}' nemá 2 čísla. Kontrola vstupu nutná!");
        return;
    }

    originalA.Add(int.Parse(numStrings[0]));
    originalB.Add(int.Parse(numStrings[1]));
}

if (originalA.Count == 0)
{
    Console.WriteLine("Chyba: Nebyla načtena žádná data.");
    return;
}

Console.WriteLine($"Úspěšně načteno {originalA.Count} párů čísel.");
Console.WriteLine("==========================================");


// ==========================================
// --- ŘEŠENÍ PART 1: PŮVODNÍ VZDÁLENOST BEZ VÝMĚNY ---
// ==========================================

Console.WriteLine("--- ZAHÁJENÍ ŘEŠENÍ PART 1 ---");

// Vytvoříme kopie pro Part 1, které seřadíme.
var finalA = originalA.ToList();
var finalB = originalB.ToList();

// 1. Seřazení seznamů (Klíčový krok pro Part 1)
finalA.Sort();
finalB.Sort();

// 2. Vypočítání Total Distance pro Part 1
long part1Distance = 0; 

for (int i = 0; i < finalA.Count; i++)
{
    // Používáme long pro bezpečný součet.
    part1Distance += Math.Abs((long)finalA[i] - (long)finalB[i]);
}

Console.WriteLine("--- VÝSLEDEK PART 1 ---");
Console.WriteLine($"Celková vzdálenost bez výměny (Part 1 Answer): {part1Distance}");
Console.WriteLine("==========================================");


// ==========================================
// --- ŘEŠENÍ PART 2: MINIMÁLNÍ VZDÁLENOST PO JEDNÉ VÝMĚNĚ ---
// ==========================================

Console.WriteLine("--- ZAHÁJENÍ ŘEŠENÍ PART 2 ---");

long minTotalDistance = long.MaxValue; // Nastavíme na maximum pro hledání minima

// Iterujeme přes všechny možné páry prvků, které můžeme vyměnit (N^2 operací)
for (int i = 0; i < originalA.Count; i++) // Prvek z listu A k výměně
{
    for (int j = 0; j < originalB.Count; j++) // Prvek z listu B k výměně
    {
        var tempA = originalA.ToList();
        var tempB = originalB.ToList();
        
        // Provedení výměny
        int temp = tempA[i];
        tempA[i] = tempB[j];
        tempB[j] = temp;

        // Seřadíme zkopírované seznamy
        tempA.Sort();
        tempB.Sort();

        // Vypočítáme Total Distance pro tuto konkrétní výměnu
        long currentDistance = 0;
        for (int k = 0; k < tempA.Count; k++)
        {
            currentDistance += Math.Abs((long)tempA[k] - (long)tempB[k]);
        }
        
        // Uložíme nejmenší nalezenou vzdálenost
        if (currentDistance < minTotalDistance)
        {
            minTotalDistance = currentDistance;
        }
    }
}

Console.WriteLine("--- VÝSLEDEK PART 2 ---");
Console.WriteLine($"Nejmenší vzdálenost po jedné výměně (Part 2 Answer): {minTotalDistance}");
Console.WriteLine("==========================================");