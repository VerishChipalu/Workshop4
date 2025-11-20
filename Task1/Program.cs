using System;

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student();
        Student s2 = new Student();

        s1.name = "Verish";
        s1.age = 22;
        s1.address = "Dharan";

        s2.name = "Chipalu";
        s2.age = 24;
        s2.address = "Kathmandu";

        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        Console.WriteLine("\nStudent 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        Console.WriteLine("\nSchool: " + Student.school);
    }
}