using System.ComponentModel.Design;

bool pokracovat = true;
while (true)
{
Console.WriteLine("Matematicke menu");
Console.WriteLine("1.Vypocet faktorialu");
Console.WriteLine("2.Vypocet Mocniny");
Console.WriteLine("3.Ukoncit"); 
Console.WriteLine("------------------------");
Console.Write("Zvolte akci (1-3): ");
string volbaString = Console.ReadLine();
if (int.TryParse (volbaString, out int volba))
{
    Console.WriteLine();
    switch (volba)
    {
        case 1:
            VypocetFaktorialu();
            break;
        case 2:
            VypocetMocniny();
            break;
        case 3:
            Pokracovat = false;
            Console.WriteLine("Program ukoncen.");
            break;
        default:
            Console.WriteLine("neplatne volba zvolte cislo 1,2,3");
            break;
    }
}
else
{
    Console.WriteLine("neplatna volba");
}

        