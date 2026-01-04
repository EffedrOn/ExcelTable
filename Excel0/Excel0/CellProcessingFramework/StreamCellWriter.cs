using System.Text;

namespace CellProcessingFramework;

/// <summary>
/// Writes cells to a text stream. Cells are separated by spaces and newlines.
/// Empty cells are represented as [].
/// </summary>
public sealed class StreamCellWriter : IDisposable
{
    private readonly TextWriter _writer;
    private bool _disposed;
    private bool _isFirstCellInRow = true;

    public StreamCellWriter(TextWriter writer)
    {
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
    }

    /// <summary>
    /// Writes a cell value to the stream.
    /// </summary>
    /// <param name="cellValue">The cell value to write. Empty string will be written as [].</param>
    public void WriteCell(string cellValue)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(StreamCellWriter));

        // Add space separator before cell (except for first cell in row)
        if (!_isFirstCellInRow)
        {
            _writer.Write(' ');
        }

        // Write cell value, or [] for empty cells
        if (string.IsNullOrEmpty(cellValue))
        {
            _writer.Write("[]");
        }
        else
        {
            _writer.Write(cellValue);
        }

        _isFirstCellInRow = false;
    }

    /// <summary>
    /// Writes an end-of-line marker (newline) to start a new row.
    /// </summary>
    public void WriteEndOfLine()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(StreamCellWriter));

        _writer.WriteLine();
        _isFirstCellInRow = true;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _writer.Dispose();
    }
}