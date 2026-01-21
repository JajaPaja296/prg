// vaha v kg /vyska m x vyska m
//vaha kg {int}
// vyska cm {int}

// Program.cs
// váha v kg /výška m x výška m
// váha kg {int}
// vyska cm {int}
Console.WriteLine("zadej vysku");


float vahaFloat = 70.5f; // Příklad váhy v kg, použijte 'f' pro float
int vyskaInt = 180; // Příklad výšky v cm


float vyskaMetry = (float)vyskaInt / 100;


float bmi = vahaFloat / (vyskaMetry * vyskaMetry);


Console.WriteLine("Vaše BMI je: " + bmi);