namespace BitstampCsvParser.validation;

public static class ArgumentsValidator
{
    public static ExitCode Validate(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Please provide a file path as an argument.");

            // 2 is often used for usage errors, such as missing arguments
            // Bash builtins and many CLI tools do this,
            // so you could return 2 for the "no file path" case instead of 1. Either works.
            return ExitCode.InvalidArguments;
        }

        var path = args[0];
        
        if (Path.GetExtension(path) != ".csv")
        {
            Console.Error.WriteLine($"Invalid file type: '{path}'. Must be '.csv'");
            return ExitCode.InvalidFileType;
        }

        if (!File.Exists(path))
        {
            Console.Error.WriteLine($"File not found: '{path}'");
            return ExitCode.FileNotFound;
        }

        return ExitCode.Success;
    }
}