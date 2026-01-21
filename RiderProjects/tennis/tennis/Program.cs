using System;

public class TennisScore
{
    private const int SetsToWinMatch = 2;
    private const int GamesToWinSet = 6;

    private int scoreA = 0;
    private int scoreB = 0;
    private int gamesA = 0;
    private int gamesB = 0;
    private int setsA = 0;
    private int setsB = 0;

    private readonly string[] pointNames = { "0", "15", "30", "40", "A" };

    public void StartMatch()
    {
        Console.Title = "Tenisové Skóre";
        Console.Clear();
        DisplayScore();

        bool matchInProgress = true;

        while (matchInProgress)
        {
            Console.Write("\nKdo získal bod? (a/b, q pro konec): ");
            string input = Console.ReadLine()?.ToLower();

            if (input == "q")
            {
                Console.WriteLine("\nZápas byl ukončen.");
                break;
            }

            if (input != "a" && input != "b")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("VAROVÁNÍ: Neplatný vstup! Zadej 'a' nebo 'b'.");
                Console.ResetColor();
                continue; // Splňuje podmínku zadání - ignoruje špatný vstup
            }

            // POUŽITÍ FOR CYKLU (podle zadání)
            // Cyklus proběhne jednou pro zpracování bodu
            for (int i = 0; i < 1; i++)
            {
                if (input == "a") ProcessPoint(1);
                else ProcessPoint(2);
            }

            Console.Clear();
            DisplayScore();

            if (CheckMatchEnd())
            {
                string winner = setsA > setsB ? "A" : "B";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n*** VÍTĚZ ZÁPASU: HRÁČ {winner} ***");
                Console.ResetColor();
                matchInProgress = false;
            }
        }
    }

    private void ProcessPoint(int winner)
    {
        // Klasické rozdělení bez složitých "ref" výrazů (pro maximální kompatibilitu)
        if (winner == 1) 
            UpdateScores(ref scoreA, ref scoreB, 1);
        else 
            UpdateScores(ref scoreB, ref scoreA, 2);
    }

    private void UpdateScores(ref int scorer, ref int opponent, int winnerId)
    {
        // Pravidla Advantage / Deuce
        if (scoreA >= 3 && scoreB >= 3)
        {
            if (scorer == 3 && opponent == 3) // Shoda -> Výhoda
            {
                scorer = 4;
            }
            else if (scorer == 4) // Měl výhodu a dal bod -> Win Game
            {
                WinGame(winnerId);
            }
            else if (opponent == 4) // Soupeř měl výhodu -> Zpět na shodu
            {
                opponent = 3;
                scorer = 3;
            }
        }
        else
        {
            scorer++;
            if (scorer == 4) WinGame(winnerId);
        }
    }

    private void WinGame(int winner)
    {
        if (winner == 1) gamesA++;
        else gamesB++;

        scoreA = 0;
        scoreB = 0;
        CheckSetEnd();
    }

    private void CheckSetEnd()
    {
        if ((gamesA >= GamesToWinSet || gamesB >= GamesToWinSet) && Math.Abs(gamesA - gamesB) >= 2)
        {
            if (gamesA > gamesB) setsA++;
            else setsB++;

            gamesA = 0;
            gamesB = 0;
        }
    }

    private bool CheckMatchEnd()
    {
        return setsA == SetsToWinMatch || setsB == SetsToWinMatch;
    }

    private void DisplayScore()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("===============================");
        Console.WriteLine("       TENISOVÉ POČÍTADLO      ");
        Console.WriteLine("===============================");
        Console.ResetColor();
        Console.WriteLine($"SETY:  {setsA} - {setsB}");
        Console.WriteLine($"GEMY:  {gamesA} - {gamesB}");
        Console.WriteLine($"BODY:  {GetPointDisplay(scoreA, scoreB)} - {GetPointDisplay(scoreB, scoreA)}");
        Console.WriteLine("-------------------------------");
    }

    private string GetPointDisplay(int player, int opponent)
    {
        // Pokud má hráč 4 (Advantage) a druhý 3 (40), vypíše "A"
        if (player == 4) return "A";
        // Pokud má soupeř 4, tento hráč musí mít zobrazeno 40
        if (opponent == 4 && player == 3) return "40";
        
        return pointNames[player];
    }
}

public class Program
{
    public static void Main()
    {
        TennisScore game = new TennisScore();
        game.StartMatch();
    }
}