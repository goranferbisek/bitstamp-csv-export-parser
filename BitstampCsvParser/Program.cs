using BitstampCsvParser.validation;

namespace BitstampCsvParser;

public class Program
{
    public static void Main(string[] args)
    {
        var exitCode = ArgumentsValidator.Validate(args);
        if (exitCode != 0)
        {
            Environment.Exit((int) exitCode);
        }

        Console.WriteLine("Parse file here!");
    }
}