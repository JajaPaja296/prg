//Ukol 1: Funkce s navratnou hodnotou
int Bigger(int a, int b)
{
    if (a > b)
    {
        return a;
    }
    else
    {
        return b;
    }
}
//Ukol 2-sude nebo liche
bool IsEven(int number)
{
    if (number % 2 == 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}

Console.Write("Zadej číslo pro kontrolu sudosti: ");
int n = int.Parse(Console.ReadLine());
if (IsEven(n))
{
    Console.WriteLine("Sudé");
}
else
{
    Console.WriteLine("Liché");
}

//Úkol 3:Odpocitavani
void Countdown(int n)
{
    for (int i = n; i >= 1; i--)
    {
        Console.WriteLine(i);
    }
}
//Ukol 4-Soucet cisel
int SumFromOne(int n)
{
    int sum = 0;
    for (int i = 1; i <= n; i++)
    {
        sum += i; 
    }
    return sum;
}

//Ukol 5: Mini menu
bool run = true;
while (run)
{
    Console.WriteLine("\n1 - Pozdrav");
    Console.WriteLine("2 - Soucet dvou cisel");
    Console.WriteLine("3 - Konec");
    Console.Write("vyber volbu: ");
    
    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            Console.WriteLine("Ahoj uzivateli!");
            break;
        case "2":
            Console.Write("Zadej prvni cislo: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Zadej druhe cislo: ");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine($"Soucet je: {a + b}");
            break;
        case "3":
            run = false;
            Console.WriteLine("Ukoncuji program");
            break;
        default:
            Console.WriteLine("Neplatna volba skus to znovu");
            break;
    }
}