//Handles exceptions and outputs error messages
using System.IO;

namespace FileProcessingConsoleAppFramework;

public class AppErrorHandler(TextWriter errorOutput)
{
    protected TextWriter ErrorOutput { get; } = errorOutput;

    public void ExecuteProgram(IProgramCore programCore, string[] args)
    {
        try
        {
            programCore.Run(args);
        }
        catch (InvalidArgumentsApplicationException)
        {
            ErrorOutput.WriteLine("Argument Error");
        }
        catch (FileAccessErrorApplicationException)
        {
            ErrorOutput.WriteLine("File Error");
        }
    }
}

