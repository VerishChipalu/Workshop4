using System;

class Program
{
    static void Main(string[] args)
    {
        // -------------------------
        // PART 1: Enum & Day Input
        // -------------------------

        Console.Write("Enter a day: ");
        string day = Console.ReadLine().Trim().ToLower();

        DayType type;

        if (day == "friday" || day == "saturday")
        {
            type = DayType.Weekend;
        }
        else
        {
            type = DayType.Weekday;
        }

        Console.WriteLine($"It is: {type}");

        // -------------------------
        // PART 2: Record Example
        // -------------------------

        // Create first book object
        Book book1 = new Book("The Silent Patient", "Alex Michaelides", 999.99);

        // Create second object using "with" expression
        Book book2 = book1 with
        {
            title = "The Girl on the Train",
            price = 799.50
        };

        // Print first object
        Console.WriteLine("\nFirst Book Details:");
        Console.WriteLine(book1);

        // Deconstruct second record
        var (title, author, price) = book2;

        // Print deconstructed values
        Console.WriteLine("\nSecond Book (Deconstructed):");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");

        Console.ReadLine();
    }
}