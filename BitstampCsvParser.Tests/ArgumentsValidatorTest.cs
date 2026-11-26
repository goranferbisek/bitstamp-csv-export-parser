using BitstampCsvParser.validation;

namespace BitstampCsvParser.Tests;

public class ArgumentsValidatorTest : IDisposable
{
    private readonly string _tempDir = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(_tempDir, true);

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

            Assert.Equal(ExitCode.InvalidArguments, exitCode);
            Assert.Contains("Please provide a file path as an argument", writer.ToString());
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    private string CreateTempFile(string name)
    {
        var path = Path.Combine(_tempDir, name);
        File.WriteAllText(path, "value1,value2,value3");
        return path;
    }

    [Fact]
    public void FilePathGiven_PathNotValid_ExitCodeFileNotFound()
    {
        var missingPath = Path.Combine(_tempDir, "missing.csv");
        var exitCode = ArgumentsValidator.Validate([missingPath]);
        Assert.Equal(ExitCode.FileNotFound, exitCode);
    }
    
    [Fact]
    public void FilePathGiven_PathIsValid_ExitCodeSuccess()
    {
        var tempFile = CreateTempFile("temp.csv");
        var exitCode = ArgumentsValidator.Validate([tempFile]);
        Assert.Equal(ExitCode.Success, exitCode);
    }
    
    [Fact]
    public void FilePathGiven_PathHasCsvExtension_ExitCodeInvalidFileType()
    {
        var tempFile = CreateTempFile("temp.text");
        var exitCode = ArgumentsValidator.Validate([tempFile]);
        Assert.Equal(ExitCode.InvalidFileType, exitCode);
    }
    
    [Fact]
    public void CheckCsvFileExtensionFirst_CheckFileExistsSecond()
    {
        var nonExistentCsvFilePath = "nonexistent.txt";
        var exitCode = ArgumentsValidator.Validate([nonExistentCsvFilePath]);
        Assert.Equal(ExitCode.InvalidFileType, exitCode);
    }

    [Fact]
    private void GivenMoreThanOneArgument_ReturnError()
    {
        var exitCode = ArgumentsValidator.Validate(["arg1", "arg2"]);
        Assert.Equal(ExitCode.InvalidArguments, exitCode);
    }   
}