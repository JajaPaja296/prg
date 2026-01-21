using System.Diagnostics.Tracing;

 void FrameWork(string word)
{
    int delkaHrany = word.Length + 4;
    string hrana = new string('+', delkaHrany);
    Console.WriteLine(hrana);
    Console.WriteLine("+"+" " + "word" + "" + "+");
    Console.WriteLine(hrana);
}
FrameWork("cau");

