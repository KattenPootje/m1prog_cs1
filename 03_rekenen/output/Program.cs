namespace output;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        int a = 1;
        double b = 1.9;
        float x = 0.9f;
        bool ja = true;

        // Oefenoutput met verschillende variabelen
        Console.WriteLine("mijn int met de naam a heeft als waarde " + a);
        Console.WriteLine("mijn double met de naam b heeft als waarde " + b);
        Console.WriteLine("mijn float met de naam x heeft als waarde " + x);
        Console.WriteLine("mijn bool met de naam ja heeft als waarde " + ja);

        // Zelf een extra zin maken met twee variabelen
        Console.WriteLine("De som van a en b is: " + (a + b));
    }
}
