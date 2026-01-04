using System.Text;
namespace CellProcessingFramework;

/// <summary>
/// Reads cells from a text stream. Cells are separated by spaces and newlines.
/// Empty cells are represented as [].
/// </summary>
public sealed class StreamCellReader : ICellReader
{
    private readonly TextReader _reader;
    private readonly StringBuilder _sb = new();
    private bool _pendingEndOfLine;
    private bool _disposed;

    public StreamCellReader(TextReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public Cell ReadCell()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(StreamCellReader));

        // If we have an EndOfLine pending (produced when we encountered \n but had a cell to flush first),
        // return it now.
        if (_pendingEndOfLine)
        {
            _pendingEndOfLine = false;
            return new Cell(CellType.EndOfLine);
        }

        while (true)
        {
            int r = _reader.Read();
            if (r == -1) // EOF
            {
                if (_sb.Length > 0)
                {
                    string cellValue = ProcessCellValue(_sb.ToString());
                    _sb.Clear();
                    return new Cell(cellValue);
                }
                return new Cell(CellType.EndOfInput);
            }

            char ch = (char)r;

            // Normalize CRLF: treat \r (if followed by \n) as single newline.
            if (ch == '\r')
            {
                // Peek next char, if it's '\n' consume it so we don't emit two newlines.
                int peek = _reader.Peek();
                if (peek == '\n')
                {
                    _reader.Read(); // consume '\n'
                }

                // If we have a pending cell, flush it and set pending EndOfLine for next call.
                if (_sb.Length > 0)
                {
                    string cellValue = ProcessCellValue(_sb.ToString());
                    _sb.Clear();
                    _pendingEndOfLine = true; // next ReadCell() will return EndOfLine
                    return new Cell(cellValue);
                }

                // No pending cell: emit EndOfLine now.
                return new Cell(CellType.EndOfLine);
            }

            if (ch == '\n')
            {
                if (_sb.Length > 0)
                {
                    string cellValue = ProcessCellValue(_sb.ToString());
                    _sb.Clear();
                    _pendingEndOfLine = true;
                    return new Cell(cellValue);
                }
                return new Cell(CellType.EndOfLine);
            }

            // Treat space as cell separator
            if (ch == ' ')
            {
                if (_sb.Length > 0)
                {
                    string cellValue = ProcessCellValue(_sb.ToString());
                    _sb.Clear();
                    return new Cell(cellValue);
                }
                // otherwise skip consecutive separators
                continue;
            }

            // Normal character: accumulate into current cell
            _sb.Append(ch);
            // continue loop to read more characters and expand the cell
        }
    }

    /// <summary>
    /// Processes the cell value. Returns the value as-is (no conversion).
    /// This is actually leftover and should be probably deleted!!
    /// </summary>
    private static string ProcessCellValue(string value)
    {
        return value;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _reader.Dispose();
    }
}