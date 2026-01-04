// Author: Šimon Fabuš
// Subject : C#
// Task: Excel0 - So simple? Give me some challenge.
// Sources:  https://gemini.google.com/share/0433fcf0bf97   https://gemini.google.com/share/169bebeb3555
using FileProcessingConsoleAppFramework;

namespace Excel0;

public class Program
{
    public static void Main(string[] args)
    {
        var errorHandler = new AppErrorHandler(Console.Out);
        var programCore = new ExcelApp.ExcelProgramCore();
        errorHandler.ExecuteProgram(programCore, args);
    }
}

