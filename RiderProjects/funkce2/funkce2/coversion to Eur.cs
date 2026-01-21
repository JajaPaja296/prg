double CovertToEuro(double czk)

{
    double eur = czk / 25;
    return eur;
    Console.WriteLine($"hodnota v EUR:{eur}");
}
Console.WriteLine("zadejte CZK");
string input = Console.ReadLine();
double czk = double.Parse(input);
double eur = CovertToEuro(czk);


