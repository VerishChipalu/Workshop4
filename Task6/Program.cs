class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        bool isMarksValid = int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total marks: ");
        bool isTotalValid = int.TryParse(Console.ReadLine(), out int total);



        double percentage = (double)marks / total * 100;



        Console.WriteLine("Percentage: " + percentage + "%");
    }
}