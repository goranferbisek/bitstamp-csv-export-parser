using BitstampCsvParser.validation;

namespace BitstampCsvParser.Tests;

public class ArgumentsValidatorTest
{
    [Fact]
    public void Empty_ArgsArray_PrintsUsageMessage_ExitCodeMissingArguments()
    {
        // temporarily change console error
        var originalError = Console.Error;
        using var writer = new StringWriter();
        Console.SetError(writer);

        try
        {
            string[] args = [];
            var exitCode = ArgumentsValidator.Validate(args);

            Assert.Equal(ExitCode.MissingArguments, exitCode);
            Assert.Contains("Please provide a file path as an argument", writer.ToString());
        }
        finally
        {
            Console.SetError(originalError);
        }
    }
}