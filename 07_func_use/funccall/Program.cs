namespace funccall;

class Program
{
    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Hello, World!");
        Console.Clear();
        Console.Write("....X....");
        Console.SetCursorPosition(4, 0);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("?");
        Console.ForegroundColor = ConsoleColor.White;
        Console.ResetColor();
    }
}
