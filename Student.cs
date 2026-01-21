using System;

class Student
{
    public int age;
    public string name;

    // Konstruktor musí být uvnitř třídy
    public Student(int age, string name) 
    {
        this.name = name;
        this.age = age;
    }

    // Metoda musí být uvnitř třídy
    public void Greet()
    {
        Console.WriteLine("Greeting..." + name);
    }
}