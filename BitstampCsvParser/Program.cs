namespace BitstampCsvParser;

public class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Please provide a file path as an argument.");
            
            // 2 is often used for usage errors, such as missing arguments
            // Bash builtins and many CLI tools do this,
            // so you could return 2 for the "no file path" case instead of 1. Either works.
            
            Environment.Exit(2); // return 2; no need set Main to return an int
        }

        Console.WriteLine("Parse file here!");
    }
}