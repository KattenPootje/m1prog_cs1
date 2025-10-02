namespace plus;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        int leeftijdStudent = 16;

        // Verjaren (ouder worden)
        leeftijdStudent = leeftijdStudent + 1;

        Console.WriteLine("Year 1 Happy birthday!");
        Console.WriteLine("Je bent nu " + leeftijdStudent);
    }
}
