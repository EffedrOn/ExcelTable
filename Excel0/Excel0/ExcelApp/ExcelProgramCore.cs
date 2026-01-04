/* Implements IProgramCore, orchestrates the workflow */
using System.IO;
using FileProcessingConsoleAppFramework;
using System.Text;
using CellProcessingFramework;

namespace ExcelApp;

public class ExcelProgramCore : IProgramCore
{
    /// <summary>
    /// Main execution method that orchestrates the Excel table transformation process.
    /// Workflow: Validate arguments -> Open input file -> Open output file -> Fill the table -> Transform -> Write transformed to output file
    /// </summary>
    public void Run(string[] args)
    {
        using var fileState = new ArgsToFileState(args);

        // Validate argument count (expecting 2 arguments: input_file output_file)
        fileState.CheckArgumentCount(2);

        // Open input file
        fileState.OpenInputFile(0);

        // Open output file
        fileState.OpenOutputFile(1);

        // Create and load the Excel table from input file
        var excelTable = LoadTableFromStream(fileState.InputStream!);
        
//        excelTable.PrintTable();
        // Evaluate the expressions in built excelTable
        var evaluator = new ExcelEvaluator(excelTable);
        evaluator.EvaluateAll();

        //excelTable.PrintTable();
        // Write the evaluated table to output file
        excelTable.WriteToStream(fileState.OutputStream!);
        
    }

    /// <summary>
    /// Loads an ExcelTable from the given input stream by reading cells and building rows.
    /// </summary>
    /// <param name="inputStream">The input stream to read from.</param>
    /// <returns>A populated ExcelTable instance.</returns>
    private ExcelTable LoadTableFromStream(Stream inputStream)
    {
        var excelTable = new ExcelTable();

        // Read cells and build the table
        using var reader = new StreamReader(inputStream, Encoding.UTF8, leaveOpen: true);
        using var cellReader = new StreamCellReader(reader);

        // Temporary storage for the row currently being built
        var currentRow = new List<Cell>();

        while (true)
        {
            Cell cell = cellReader.ReadCell();

            if (cell.Type == CellType.EndOfInput)
            {
                // Edge Case: If the file didn't end with a newline,
                // might have a dangling row waiting to be added.
                if (currentRow.Count > 0)
                {
                    excelTable.AddRow(currentRow);
                }
                break;
            }

            if (cell.Type == CellType.EndOfLine)
            {
                // The row is complete. "Commit" it to the excelTable.
                excelTable.AddRow(currentRow);

                // Reset for the next row
                currentRow = new List<Cell>();
            }
            else // It is a standard Cell
            {
                // Just append. No index calculations needed.
                currentRow.Add(cell);
            }
        }

        return excelTable;
    }
}

