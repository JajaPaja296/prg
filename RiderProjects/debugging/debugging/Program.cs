// uprav funkci//
void Greet()
{
    Console.WriteLine("Ahoj!");
}
Greet();
Greet();
Greet();
//ukol 2-dopln podminky 
int number = int.Parse(Console.ReadLine());
if (number > 0)
{
    Console.WriteLine("Kladné číslo");
}
else if (number < 0)
{
    Console.WriteLine("Záporné číslo");
}
else
{
    Console.WriteLine("Nula");
}
//oprav cyklus while
int i = 0;
while (i <= 5);
{
    Console.WriteLine(i);
    i++;
}
// ukol 4-funkce s parametrem
void PrintText(string text)
{
    Console.WriteLine(text);
}
PrintText("Programovani je zabava");
// ukol 5 - oprava cyklu for
for (int j = 0; j < 5; j++);
{
    Console.Write("*");
}