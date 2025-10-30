namespace _01_loops;

class Program
{
    static void Main(string[] args)
    {
        double[] nummers = {5.50, 6.25, 7.10};
        
        for(int i =0; i< nummers.Length; i++)
        {
            Console.WriteLine(i +": " + nummers[i]);
        }
    }
}
