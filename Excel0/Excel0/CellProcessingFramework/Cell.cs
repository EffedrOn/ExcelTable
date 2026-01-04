namespace CellProcessingFramework;

public enum CellType { EndOfInput = 0, Cell, EndOfLine }

/// <summary>
/// Represents a cell in the Excel processing framework. Can represent actual cell data,
/// end-of-line markers, or end-of-input markers when reading from streams.
/// I think this is the main problem of my solution, since i have to often get the actual value of the cells
/// And logically it doesnt feel very pure to have EndOfInput and Cell itself with its value in one type.
/// </summary>
public readonly record struct Cell(CellType Type, string? Value = null)
{
    /// <summary>
    /// Creates a cell with the specified value. The cell type is automatically set to Cell.
    /// </summary>
    /// <param name="cellValue">The value of the cell.</param>
    public Cell(string cellValue) : this(CellType.Cell, cellValue) { }
}