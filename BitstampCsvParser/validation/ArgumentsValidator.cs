namespace BitstampCsvParser.validation;

public static class ArgumentsValidator
{
    public static ExitCode Validate(string[] args)
    {
        if (args.Length == 1)
        {
            if (!File.Exists(args[0]))
            {
                Console.Error.WriteLine($"File not found: '{args[0]}'");
                return ExitCode.FileNotFound;
            }
            
            if (Path.GetExtension(args[0]) != ".csv")
            {
                Console.Error.WriteLine($"Invalid file type: '{args[0]}'. Must be '.csv'");
                return ExitCode.InvalidFileType;
            }
        }

        if (args.Length == 0)
        {
            Console.Error.WriteLine("Please provide a file path as an argument.");
            
            // 2 is often used for usage errors, such as missing arguments
            // Bash builtins and many CLI tools do this,
            // so you could return 2 for the "no file path" case instead of 1. Either works.
            return ExitCode.MissingArguments;
        }

        return ExitCode.Success; // no error
    }
}