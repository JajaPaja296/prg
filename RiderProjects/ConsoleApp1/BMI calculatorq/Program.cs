// vaha v kg /vyska m x vyska m
//vaha kg {int}
// vyska cm {int}

Console.WriteLine("zadejvahu");
string vstupVaha = Console.ReadLine();
float vaha = float.Parse(vstupVaha);


Console.WriteLine("zadej vysku");
string vstupvaha = Console.ReadLine();
float vyska = float.Parse(vstupvaha); /100f;

float bmi = vaha / (vyska * vyska);
Console.WriteLine($"BMI: {bmi}");
