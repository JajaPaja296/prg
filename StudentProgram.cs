using System;

Student student = new Student(17, "Jindra");

Console.WriteLine("Student Name: " + student.name);

student.Greet();
ChangeStudent(student);

student.Greet();

void ChangeStudent(Student s)
{
    s.name = "Nothing";
}