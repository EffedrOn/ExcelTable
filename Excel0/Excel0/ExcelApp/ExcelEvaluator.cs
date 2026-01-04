namespace ExcelApp;
using System.Text.RegularExpressions;
public class ExcelEvaluator
{
    private readonly ExcelTable _table;
    
    // To detect circular dependencies (e.g., A1 -> B1 -> A1)
    // We track which cells are currently in the recursion stack
    private readonly HashSet<(int row, int col)> _visiting = new();

    public ExcelEvaluator(ExcelTable table)
    {
        _table = table;
    }

    public void EvaluateAll()
    {
        // Get the list of all cells that need evaluation
        var expressions = _table.GetExpressionCells();

        foreach (var (row, col) in expressions)
        {
            try 
            {
                // We clear the "visiting" stack for every new start point
                _visiting.Clear();
                int result = EvaluateCell(row, col);
                
                // Update the table with the calculated result
                _table.SetCell(row, col, result.ToString());
            }
            catch (InvalidOperationException)
            {
                // Handle cycles or errors
                _table.SetCell(row, col, "#CYCLE!");
            }
            catch (Exception)
            {
                _table.SetCell(row, col, "#ERROR!");
            }
        }
    }

    // Recursive function
    private int EvaluateCell(int row, int col)
    {
        // 1. Check for Cycles
        if (_visiting.Contains((row, col)))
             throw new InvalidOperationException("Circular dependency detected");

        string content = _table.GetCell(row, col);

        // 2. Base Case: If it's empty or a number, return it
        if (string.IsNullOrEmpty(content)) return 0; // empty cells = 0
        if (int.TryParse(content, out int val)) return val;

        // 3. Recursive Case: It is an expression (starts with =)
        if (content.StartsWith("="))
        {
            _visiting.Add((row, col)); // Mark as being visited
            
            // REMOVE the "=" and parse the rest
            string formula = content.Substring(1); 
            
            // HERE is where you implement your parsing logic
            // e.g., Split by '+', resolve references like "A2"
            int result = ParseAndCalculate(formula);

            _visiting.Remove((row, col)); // Unmark
            return result;
        }

        return 0; // Fallback
    }

    private int ParseAndCalculate(string formula)
    {
        // Tokenize: split by operators, keeping operators in result
        // Example: "A1+B2*C3" -> ["A1", "+", "B2", "*", "C3"]
        string[] tokens = Regex.Split(formula, @"([+\-*/])");
        
        // Remove empty strings that might result from split
        tokens = tokens.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
        
        if (tokens.Length == 0)
            throw new ArgumentException("Invalid formula: empty expression");
        
        // Parse using recursive descent parser with operator precedence
        int position = 0;
        return ParseExpression(tokens, ref position);
    }

    /// <summary>
    /// Parses an expression: Term (('+' | '-') Term)*
    /// Handles addition and subtraction with lowest precedence.
    /// </summary>
    private int ParseExpression(string[] tokens, ref int position)
    {
        int result = ParseTerm(tokens, ref position);
        
        while (position < tokens.Length)
        {
            string op = tokens[position];
            if (op == "+" || op == "-")
            {
                position++; // consume operator
                int right = ParseTerm(tokens, ref position);
                
                var calculator = new Calculator();
                result = calculator.Calculate(result, right, op);
            }
            else
            {
                // Not a + or -, stop parsing expression
                break;
            }
        }
        
        return result;
    }

    /// <summary>
    /// Parses a term: Factor (('*' | '/') Factor)*
    /// Handles multiplication and division with higher precedence.
    /// </summary>
    private int ParseTerm(string[] tokens, ref int position)
    {
        int result = ParseFactor(tokens, ref position);
        
        while (position < tokens.Length)
        {
            string op = tokens[position];
            if (op == "*" || op == "/")
            {
                position++; // consume operator
                int right = ParseFactor(tokens, ref position);
                
                var calculator = new Calculator();
                result = calculator.Calculate(result, right, op);
            }
            else
            {
                // Not a * or /, stop parsing term
                break;
            }
        }
        
        return result;
    }

    /// <summary>
    /// Parses a factor: CellReference | Number
    /// A factor is the smallest unit - either a cell reference or a literal number.
    /// </summary>
    private int ParseFactor(string[] tokens, ref int position)
    {
        if (position >= tokens.Length)
            throw new ArgumentException("Invalid formula: unexpected end of expression");
        
        string token = tokens[position];
        position++; // consume the token
        
        // Check if it's a literal number
        if (int.TryParse(token, out int number))
        {
            return number;
        }
        
        // Otherwise, treat it as a cell reference
        return EvaluateOperand(token);
    }
    private int EvaluateOperand(string cellReference)
    {
        // Parse the cell reference to get (row, col)
        var (row, col) = ExcelTable.ParseCellReference(cellReference);
        
        // Recursively evaluate this cell
        // This will return:
        // - The number if the cell contains a number
        // - 0 if the cell is empty
        // - The calculated result if the cell contains an expression (recursive call)
        return EvaluateCell(row, col);
    }
}