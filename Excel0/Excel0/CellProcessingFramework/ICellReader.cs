namespace CellProcessingFramework;

public interface ICellReader : IDisposable
{
    /// <summary>
    /// Reads the next cell from the input stream.
    /// Returns a Cell with Type EndOfLine when a new row is encountered.
    /// Returns a Cell with Type EndOfInput when end of file is reached.
    /// Returns a Cell with Type Cell containing the cell value (empty string for []).
    /// </summary>
    Cell ReadCell();
}