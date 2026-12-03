namespace FizzBuzzTask;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string (7-100 characters)");
        string? input = Console.ReadLine();

        var detector = new FuzzBuzzDetector();

        try
        {
            FizzBuzzResult res = detector.GetOverLapping(input ?? "");
            Console.WriteLine();
            Console.WriteLine("Output:");
            Console.WriteLine(res.Result);
            Console.WriteLine();
            Console.WriteLine($"Fizz Count: {res.FizzCount}");
            Console.WriteLine();
            Console.WriteLine($"Buzz Count: {res.BuzzCount}");
            Console.WriteLine();
            Console.WriteLine($"FizzBuzz Count: {res.FizzBuzzCount}");
            Console.WriteLine();
            Console.WriteLine($"Total Count: {res.Count}");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
