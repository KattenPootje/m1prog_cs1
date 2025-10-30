namespace math;

class Program
{
    static void Main(string[] args)
    {
        double kleiner = 9;
        double groter = 19;
        double getal1 = 16;
        double getal2 = 20;
        double getal3 = 30;

        double welkeIsKleiner = Math.Min(kleiner, groter);
        double welkeIsGroter = Math.Max(kleiner, groter);
        double clamp = Math.Clamp(getal1, getal2, getal3);
        double sqrt = Math.Sqrt(getal1);

        Console.WriteLine(welkeIsKleiner + " is de kleinste van " + kleiner + " en " + groter);
        Console.WriteLine(welkeIsGroter + " is de grootste van " + kleiner + " en " + groter);
        Console.WriteLine("het clamp resultaat van " + getal1 + " met min " + getal2 + " en max " + getal3 + " is " + clamp);
        Console.WriteLine("de sqrt van " + getal1 + " is " + sqrt);
    }
}
