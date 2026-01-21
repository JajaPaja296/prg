void Greet(string name)
{
    Console.WriteLine($"Hello {name}");
}

int AddTwoNumbers(int a, int b)
{
    return a + b;
}
void MakeDouble(int x = 7)
{
    x = x * 2;
}

Greet("Jindra");

int z = AddTwoNumbers(3,4);

Console.WriteLine(z);
MakeDouble(z);
Console.WriteLine(z);
