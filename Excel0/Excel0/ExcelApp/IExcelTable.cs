using System.Collections.Generic;
using CellProcessingFramework;

namespace ExcelApp;

/// <summary>
/// Interface for Excel table operations.
/// Represents a table with cells accessible by row (1-based) and column (Excel notation: A, B, ..., Z, AA, ...).
/// Tracks which cells contain expressions for evaluation.
/// </summary>
public interface IExcelTable
{
    /// <summary>
    /// Gets the number of rows in the table.
    /// </summary>
    int RowCount { get; }

    /// <summary>
    /// Gets the number of columns in the specified row (1-based index).
    /// </summary>
    int GetColumnCount(int rowIndex);

    /// <summary>
    /// Adds a complete row to the spreadsheet.
    /// The row is added as a new row at the end of the table.
    /// </summary>
    void AddRow(List<Cell> row);

    /// <summary>
    /// Adds a cell value at the specified position.
    /// Rows and columns are 1-based (row 1, column 1 = A1).
    /// </summary>
    void SetCell(int row, int col, string value);

    /// <summary>
    /// Adds a cell value at the specified position using Excel column notation (e.g., "A1", "B2", "AA10").
    /// </summary>
    void SetCell(string cellReference, string value);

    /// <summary>
    /// Gets the cell value at the specified position.
    /// Returns empty string if cell doesn't exist.
    /// </summary>
    string GetCell(int row, int col);

    /// <summary>
    /// Gets the cell value using Excel column notation (e.g., "A1", "B2", "AA10").
    /// </summary>
    string GetCell(string cellReference);

    /// <summary>
    /// Gets all cells that contain expressions (starting with '=').
    /// Returns as (row, column) tuples.
    /// </summary>
    IEnumerable<(int row, int col)> GetExpressionCells();

    /// <summary>
    /// Checks if a cell contains an expression.
    /// </summary>
    bool IsExpressionCell(int row, int col);

    /// <summary>
    /// Prints the table to the console in a formatted grid view.
    /// Shows cell references and values.
    /// Only displays cells that have actual values, expressions, or [].
    /// </summary>
    void PrintTable();
}