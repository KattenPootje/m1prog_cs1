using System.Formats.Asn1;

namespace en;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("is de deur met een slot?? (y/N)");
        bool doorNeedsKey = Console.ReadLine() == "y";
        Console.WriteLine("heb je de sleutel? (y/N)");
        bool hasKey = Console.ReadLine() == "y";
        Console.WriteLine("je loopt naar de deur toe");
        if (doorNeedsKey) 
        {
            Console.WriteLine("deur is op sleutel");
        }
        else if (doorNeedsKey && hasKey==false) 
        {
            Console.WriteLine("deur is op sleutel");
        }
        if (doorNeedsKey && hasKey == true)
        {
            Console.WriteLine("je gebruikt de sleuten om de deur te openen");
        }
        else if (doorNeedsKey==false && hasKey==false) 
        {
            Console.WriteLine("je loopt naar buiten en escapt granny");
        }
    }
}