using System.Collections.Generic;
using System.Linq;
using CellProcessingFramework;
using System.Text;

namespace ExcelApp;

/// <summary>
/// Represents an Excel table with cells accessible by row (1-based) and column (Excel notation: A, B, ..., Z, AA, ...).
/// Tracks which cells contain expressions for evaluation.
/// </summary>
public class ExcelTable : IExcelTable
{
    private readonly List<List<string>> _cells = new();
    private readonly HashSet<(int row, int col)> _expressionCells = new();

    /// <summary>
    /// Gets the number of rows in the table.
    /// </summary>
    public int RowCount => _cells.Count;

    /// <summary>
    /// Gets the number of columns in the specified row (1-based index).
    /// </summary>
    public int GetColumnCount(int row) => row >= 1 && row <= _cells.Count ? _cells[row - 1].Count : 0;

    /// <summary>
    /// Adds a complete row to the excelTable.
    /// The row is added as a new row at the end of the table.
    /// </summary>
    public void AddRow(List<Cell> row)
    {
        if (row == null)
            throw new ArgumentNullException(nameof(row));

        var stringRow = new List<string>();
        int col = 1; // 1-based column index for tracking expressions
        int rowIndex = _cells.Count + 1; // 1-based row index (new row being added)
        // program would crash with an OutOfMemoryException or an array size limit error before _cells.Count gets high enough to cause the + 1 overflow

        foreach (var cell in row)
        {
            string cellValue = cell.Value ?? string.Empty;
            stringRow.Add(cellValue);

            // Track if this is an expression (starts with '=')
            if (!string.IsNullOrEmpty(cellValue) && cellValue.StartsWith("="))
            {
                _expressionCells.Add((rowIndex, col));
            }

            col++;
        }

        _cells.Add(stringRow);
    }
    /// <summary>
    /// Adds a cell value at the specified position.
    /// Rows and columns are 1-based (row 1, column 1 = A1).
    /// </summary>
    public void SetCell(int row, int col, string value)
    {
        // Ensure row exists
        while (_cells.Count < row)
        {
            _cells.Add(new List<string>());
        }

        // Ensure column exists in this row
        var rowList = _cells[row - 1];
        while (rowList.Count < col)
        {
            rowList.Add(string.Empty);
        }

        // Set the cell value
        rowList[col - 1] = value;

        // Track if this is an expression (starts with '=')
        if (!string.IsNullOrEmpty(value) && value.StartsWith("="))
        {
            _expressionCells.Add((row, col));
        }
        else
        {
            _expressionCells.Remove((row, col));
        }
    }

    /// <summary>
    /// Adds a cell value at the specified position using Excel column notation (e.g., "A1", "B2", "AA10").
    /// </summary>
    public void SetCell(string cellReference, string value)
    {
        var (row, col) = ParseCellReference(cellReference);
        SetCell(row, col, value);
    }

    /// <summary>
    /// Gets the cell value at the specified position.
    /// Returns empty string if cell doesn't exist.
    /// </summary>
    public string GetCell(int row, int col)
    {
        if (row < 1 || row > _cells.Count)
            return string.Empty;

        var rowList = _cells[row - 1];

        if (col < 1 || col > rowList.Count)
            return string.Empty;

        return rowList[col - 1] ?? string.Empty;
    }

    /// <summary>
    /// Gets the cell value using Excel column notation (e.g., "A1", "B2", "AA10").
    /// </summary>
    public string GetCell(string cellReference)
    {
        var (row, col) = ParseCellReference(cellReference);
        return GetCell(row, col);
    }

    /// <summary>
    /// Gets all cells that contain expressions (starting with '=').
    /// Returns as (row, column) tuples.
    /// </summary>
    public IEnumerable<(int row, int col)> GetExpressionCells()
    {
        return _expressionCells.ToList();
    }

    /// <summary>
    /// Checks if a cell contains an expression.
    /// </summary>
    public bool IsExpressionCell(int row, int col)
    {
        return _expressionCells.Contains((row, col));
    }

    /// <summary>
    /// Converts Excel column notation (A, B, ..., Z, AA, AB, ...) to 1-based column number.
    /// </summary>
    public static int ColumnNameToNumber(string columnName)
    {
        if (string.IsNullOrEmpty(columnName))
            throw new ArgumentException("Column name cannot be empty", nameof(columnName));

        int result = 0;
        foreach (char c in columnName.ToUpperInvariant())
        {
            if (c < 'A' || c > 'Z')
                throw new ArgumentException($"Invalid column name: {columnName}", nameof(columnName));

            result = result * 26 + (c - 'A' + 1);
        }
        return result;
    }

    /// <summary>
    /// Converts 1-based column number to Excel column notation (A, B, ..., Z, AA, AB, ...).
    /// </summary>
    public static string ColumnNumberToName(int columnNumber)
    {
        if (columnNumber < 1)
            throw new ArgumentException("Column number must be >= 1", nameof(columnNumber));

        string result = string.Empty;
        while (columnNumber > 0)
        {
            columnNumber--; // Convert to 0-based
            result = (char)('A' + (columnNumber % 26)) + result;
            columnNumber /= 26;
        }
        return result;
    }

    /// <summary>
    /// Parses a cell reference like "A1", "B2", "AA10" into (row, column) tuple.
    /// Format: column letter(s) followed by row number.
    /// Returns 1-based row and column numbers.
    /// </summary>
    public static (int row, int col) ParseCellReference(string cellReference)
    {
        if (string.IsNullOrEmpty(cellReference))
            throw new ArgumentException("Cell reference cannot be empty", nameof(cellReference));

        // Find where the column name ends and row number begins
        int rowStartIndex = 0;
        for (int i = 0; i < cellReference.Length; i++)
        {
            if (char.IsDigit(cellReference[i]))
            {
                rowStartIndex = i;
                break;
            }
        }

        if (rowStartIndex == 0)
            throw new ArgumentException($"Invalid cell reference format: {cellReference}", nameof(cellReference));

        string columnName = cellReference.Substring(0, rowStartIndex);
        string rowNumberStr = cellReference.Substring(rowStartIndex);

        if (!int.TryParse(rowNumberStr, out int row) || row < 1)
            throw new ArgumentException($"Invalid row number in cell reference: {cellReference}", nameof(cellReference));

        int col = ColumnNameToNumber(columnName);

        return (row, col);
    }

    /// <summary>
    /// Formats a cell position as Excel notation (e.g., "A1", "B2", "AA10").
    /// </summary>
    public static string FormatCellReference(int row, int col)
    {
        return ColumnNumberToName(col) + row;
    }

    /// <summary>
    /// Writes the table to the given output stream.
    /// Cells are separated by spaces, rows by newlines.
    /// Empty cells are written as [].
    /// </summary>
    public void WriteToStream(Stream outputStream)
    {
        if (outputStream == null)
            throw new ArgumentNullException(nameof(outputStream));

        using var writer = new StreamWriter(outputStream, Encoding.UTF8, leaveOpen: true);
        using var cellWriter = new StreamCellWriter(writer);

        for (int row = 1; row <= RowCount; row++)
        {
            int columnCount = GetColumnCount(row); 
            
            for (int col = 1; col <= columnCount; col++)
            {
                string cellValue = GetCell(row, col);
                cellWriter.WriteCell(cellValue);
            }
            
            // Write end of line after each row (except possibly the last if it's empty)
            if (columnCount > 0)
            {
                cellWriter.WriteEndOfLine();
            }
        }
    }



    /// <summary>
    /// Prints the table to the console in a formatted grid view.
    /// Shows cell references and values.
    /// Only displays cells that have actual values, expressions, or [].
    /// </summary>
     public void PrintTable()
    {
        if (_cells.Count == 0)
        {
            Console.WriteLine("(Empty table)");
            return;
        }

        // Find the rightmost column that has at least one non-empty cell (or [])
        int maxColumns = 0;
        for (int row = 0; row < _cells.Count; row++)
        {
            var rowList = _cells[row];
            for (int col = 0; col < rowList.Count; col++)
            {
                string cellValue = rowList[col];
                // Count columns that have actual content (not empty string)
                if (!string.IsNullOrEmpty(cellValue))
                {
                    maxColumns = Math.Max(maxColumns, col + 1);
                }
            }
        }

        if (maxColumns == 0)
        {
            Console.WriteLine("(Empty table)");
            return;
        }

        // Print header with column letters
        Console.Write("     "); // Space for row numbers
        for (int col = 1; col <= maxColumns; col++)
        {
            Console.Write($"| {ColumnNumberToName(col),-10} ");
        }
        Console.WriteLine("|");

        // Print separator line
        Console.Write("-----");
        for (int col = 1; col <= maxColumns; col++)
        {
            Console.Write("+------------");
        }
        Console.WriteLine("+");

        // Print each row
        for (int row = 1; row <= _cells.Count; row++)
        {
            Console.Write($" {row,3} ");
            var rowList = _cells[row - 1];

            for (int col = 1; col <= maxColumns; col++)
            {
                string cellValue = col <= rowList.Count ? rowList[col - 1] : string.Empty;
                
                // Only display cells with actual content (values, expressions, or [])
                // Skip truly empty cells (string.Empty)
                string displayValue;
                if (string.IsNullOrEmpty(cellValue))
                {
                    // Empty cell - show as blank space
                    displayValue = "";
                }
                else
                {
                    // Has content - display it (could be value, expression, or [])
                    displayValue = cellValue;
                }
                
                // Truncate if too long
                if (displayValue.Length > 10)
                {
                    displayValue = displayValue.Substring(0, 7) + "...";
                }

                Console.Write($"| {displayValue,-10} ");
            }
            Console.WriteLine("|");
        }

        // Print summary
        Console.WriteLine($"\nTotal rows: {RowCount}");
        Console.WriteLine($"Expression cells: {_expressionCells.Count}");
        if (_expressionCells.Count > 0)
        {
            Console.Write("Expression locations: ");
            var locations = _expressionCells.Select(c => FormatCellReference(c.row, c.col));
            Console.WriteLine(string.Join(", ", locations));
        }
    }
}