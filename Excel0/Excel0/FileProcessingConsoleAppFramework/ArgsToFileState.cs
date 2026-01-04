//Handles argument validation and opens file streams for input and output files
using System;
using System.IO;

namespace FileProcessingConsoleAppFramework;

public class ArgsToFileState(string[] args) : IDisposable
{
    /// <summary>
    /// Input file stream
    /// </summary>
    public Stream? InputStream { get; private set; } = null;

    /// <summary>
    /// Output file stream
    /// </summary>
    public Stream? OutputStream { get; private set; } = null;

    public bool CheckArgumentCount(int expectedArgumentCount)
    {
        if (args.Length == expectedArgumentCount)
        {
            return true;
        }
        else
        {
            throw new InvalidArgumentsApplicationException();
        }
    }

    public void OpenInputFile(int fileNameArgIndex)
    {
        try
        {
            var fileStream = new FileStream(args[fileNameArgIndex], FileMode.Open, FileAccess.Read);
            InputStream = new BufferedStream(fileStream, 8192); // 8KB buffer
        }
        catch (FileNotFoundException)
        {
            throw new FileAccessErrorApplicationException();
        }
        catch (DirectoryNotFoundException)
        {
            throw new FileAccessErrorApplicationException();
        }
        catch (UnauthorizedAccessException)
        {
            throw new FileAccessErrorApplicationException();
        }
        catch (ArgumentException)
        {
            throw new FileAccessErrorApplicationException();
        }
        catch (IOException)
        {
            throw new FileAccessErrorApplicationException();
        }
    }

    public void OpenOutputFile(int fileNameArgIndex)
    {
        try
        {
            var fileStream = new FileStream(args[fileNameArgIndex], FileMode.Create, FileAccess.Write);
            OutputStream = new BufferedStream(fileStream, 8192); // 8KB buffer
        }
        catch (DirectoryNotFoundException)
        {
            throw new FileAccessErrorApplicationException();
        }
        catch (UnauthorizedAccessException)
        {
            throw new FileAccessErrorApplicationException();
        }
        catch (ArgumentException)
        {
            throw new FileAccessErrorApplicationException();
        }
        catch (IOException)
        {
            throw new FileAccessErrorApplicationException();
        }
    }

    public void Dispose()
    {
        InputStream?.Dispose();
        OutputStream?.Dispose();
    }
}

