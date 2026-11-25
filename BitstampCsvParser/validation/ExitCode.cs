namespace BitstampCsvParser.validation;

public enum ExitCode : int
{
    Success = 0,
    GenericError = 1,
    MissingArguments = 2,
    FileNotFound = 3,
    InvalidFileType = 4,
}