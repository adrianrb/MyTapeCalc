namespace CalcTape.Core;

/// <summary>
/// Immediate-execution (adding-machine) engine: operands are applied left to right as
/// operators are pressed, and every completed step is appended to the tape.
/// Parentheses create a nested group whose result becomes the next operand.
/// </summary>
public sealed class CalcTapeEngine
{
    private const int MaxDigits = 16;
    private static readonly char[] Digits = "0123456789".ToCharArray();

    private readonly List<TapeLine> _lines = new();
    private readonly List<string> _expression = new();
    private readonly List<GroupFrame> _groups = new();

    private decimal _accumulator;
    private decimal _grandTotal;
    private TapeOperation? _pending;
    private string _entry = string.Empty;
    private string? _entryExpression;
    private bool _entryFromGroup;
    private string _lastOperand = string.Empty;
    private TapeOperation? _lastOperation;
    private bool _justEvaluated;

    private sealed record GroupFrame(
        decimal Accumulator,
        TapeOperation? Pending,
        List<string> Expression,
        string LastOperand,
        TapeOperation? LastOperation);

    public IReadOnlyList<TapeLine> Lines => _lines;

    public decimal Accumulator => _accumulator;

    public decimal GrandTotal => _grandTotal;

    public bool JustEvaluated => _justEvaluated;

    public TapeOperation? PendingOperation => _pending;

    public int GroupDepth => _groups.Count;

    /// <summary>Text for the display above the keypad.</summary>
    public string Display => _entry.Length > 0
        ? _entry
        : _accumulator == 0m ? "0" : Format(_accumulator);

    /// <summary>Expression of the step in progress, e.g. "12 + 8".</summary>
    public string Expression => string.Join(" ", _expression);

    /// <summary>Expression text for the current entry (group text for "(...)" operands).</summary>
    private string EntryExpressionText => _entryExpression ?? _entry;

    public void InputDigit(char digit)
    {
        if (Array.IndexOf(Digits, digit) < 0)
            throw new ArgumentOutOfRangeException(nameof(digit));

        if (_entryFromGroup)
            StartNewCalculation();

        ResetAfterResultIfNeeded();
        int digitCount = _entry.Count(char.IsDigit);
        if (digitCount >= MaxDigits)
            return;

        _entry = _entry switch
        {
            "" => digit.ToString(),
            "0" => digit.ToString(),
            "-0" => "-" + digit,
            _ => _entry + digit
        };
    }

    public void InputDecimalSeparator()
    {
        if (_entryFromGroup)
            StartNewCalculation();

        ResetAfterResultIfNeeded();
        if (_entry.IndexOf('.') >= 0)
            return;

        _entry = _entry is "" ? "0." : _entry + ".";
    }

    public void Backspace()
    {
        if (_justEvaluated || _entryFromGroup)
            return;

        if (_entry.Length > 0)
        {
            _entry = _entry.Substring(0, _entry.Length - 1);
            return;
        }

        // No operand typed yet: remove the operator of the operation under construction.
        if (_pending is null)
            return;

        string previous = string.Join(" ", _expression);
        _pending = null;
        _lastOperation = null;
        _lastOperand = string.Empty;

        if (_expression.Count > 0 && IsOperatorToken(_expression[^1]))
            _expression.RemoveAt(_expression.Count - 1);

        // Keep the last tape line in sync with the removed operator.
        if (_lines.Count > 0 && _lines[^1].Kind == TapeLineKind.Calculation &&
            _lines[^1].Expression == previous)
        {
            _lines[^1] = _lines[^1] with { Expression = string.Join(" ", _expression) };
        }
    }

    public void ClearEntry()
    {
        _entry = string.Empty;
        _entryExpression = null;
        _entryFromGroup = false;
        _justEvaluated = false;
    }

    public void ClearAll()
    {
        _entry = string.Empty;
        _entryExpression = null;
        _entryFromGroup = false;
        _accumulator = 0m;
        _grandTotal = 0m;
        _pending = null;
        _lastOperation = null;
        _lastOperand = string.Empty;
        _justEvaluated = false;
        _expression.Clear();
        _groups.Clear();
        _lines.Clear();
    }

    public void ToggleSign()
    {
        if (_entry.Length > 0)
        {
            if (_entry.StartsWith("-"))
            {
                _entry = _entry.Substring(1);
                if (_entryExpression is not null)
                    _entryExpression = _entryExpression.TrimStart('-');
            }
            else
            {
                _entry = "-" + _entry;
                if (_entryExpression is not null)
                    _entryExpression = "-" + _entryExpression;
            }

            return;
        }

        if (_accumulator != 0m)
            _accumulator = -_accumulator;
    }

    public void OpenParenthesis()
    {
        if (_justEvaluated)
        {
            StartNewCalculation();
        }
        else if (_entry.Length > 0)
        {
            // Implicit multiplication: 2(3+4) behaves as 2*(3+4).
            PressOperator(TapeOperation.Multiply);
        }

        _groups.Add(new GroupFrame(
            _accumulator,
            _pending,
            new List<string>(_expression),
            _lastOperand,
            _lastOperation));

        _accumulator = 0m;
        _pending = null;
        _lastOperand = string.Empty;
        _lastOperation = null;
        _entry = string.Empty;
        _entryExpression = null;
        _entryFromGroup = false;
        _justEvaluated = false;
        _expression.Clear();
    }

    /// <summary>Closes the innermost group; returns false when there is no valid group.</summary>
    public bool CloseParenthesis()
    {
        if (_groups.Count == 0)
            return false;

        // Empty "()" or incomplete "(2+" groups are ignored.
        if (_entry.Length == 0 && _pending is null && _expression.Count == 0)
            return false;
        if (_pending is not null && _entry.Length == 0)
            return false;

        string innerText;
        decimal result;

        if (_entry.Length > 0)
        {
            decimal value = Parse(_entry);
            result = _pending is null ? value : Apply(_accumulator, _pending.Value, value);
            innerText = string.Join(" ", _expression.Append(EntryExpressionText));
        }
        else
        {
            result = _accumulator;
            innerText = string.Join(" ", _expression);
        }

        GroupFrame frame = _groups[^1];
        _groups.RemoveAt(_groups.Count - 1);

        _accumulator = frame.Accumulator;
        _pending = frame.Pending;
        _lastOperand = frame.LastOperand;
        _lastOperation = frame.LastOperation;
        _expression.Clear();
        _expression.AddRange(frame.Expression);
        _entry = FormatInput(result);
        _entryExpression = $"({innerText})";
        _entryFromGroup = true;
        _justEvaluated = false;
        return true;
    }

    public void PressOperator(TapeOperation operation)
    {
        // After "=", an operator continues from the previous result.
        if (_justEvaluated)
        {
            _justEvaluated = false;
            _expression.Clear();
            _expression.Add(Format(_accumulator));
            _pending = operation;
            _lastOperation = operation;
            _lastOperand = Format(_accumulator);
            _entry = string.Empty;
            _entryExpression = null;
            _entryFromGroup = false;
            _expression.Add(operation.Symbol());
            AddLine(string.Join(" ", _expression), _accumulator, TapeLineKind.Calculation);
            return;
        }

        if (_entry.Length == 0)
        {
            // Operator pressed twice in a row: replace the pending operation.
            if (_pending is null)
                return;

            string previous = string.Join(" ", _expression);
            _pending = operation;
            _lastOperation = operation;
            if (_expression.Count > 0 && IsOperatorToken(_expression[^1]))
                _expression[^1] = operation.Symbol();
            else
                _expression.Add(operation.Symbol());

            // Keep the last tape line in sync with the replaced operator.
            if (_lines.Count > 0 && _lines[^1].Kind == TapeLineKind.Calculation &&
                _lines[^1].Expression == previous)
            {
                _lines[^1] = _lines[^1] with { Expression = string.Join(" ", _expression) };
            }

            return;
        }

        decimal value = Parse(_entry);
        _accumulator = _pending is null ? value : Apply(_accumulator, _pending.Value, value);

        _expression.Add(EntryExpressionText);
        _pending = operation;
        _lastOperation = operation;
        _lastOperand = _entry;
        _entry = string.Empty;
        _entryExpression = null;
        _entryFromGroup = false;
        _expression.Add(operation.Symbol());
        AddLine(string.Join(" ", _expression), _accumulator, TapeLineKind.Calculation);
    }

    public void PressEquals()
    {
        // "=" closes any group left open by the user: (2+3 = -> 5.
        while (_groups.Count > 0)
        {
            if (!CloseParenthesis())
                return;
        }

        TapeOperation? operation = _pending ?? _lastOperation;

        // Nothing typed and nothing pending: only re-record an existing value once.
        if (_entry.Length == 0 && operation is null)
        {
            if (_accumulator == 0m || _justEvaluated)
                return;

            AddLine(Format(_accumulator), _accumulator, TapeLineKind.Calculation);
            _grandTotal += _accumulator;
            _justEvaluated = true;
            return;
        }

        string operandText = _entry.Length > 0
            ? _entry
            : _lastOperand.Length > 0 ? _lastOperand : Format(_accumulator);
        decimal operand = Parse(operandText);

        // No operation ever typed (e.g. "8 =" or "(2+3) ="): record the value itself.
        if (operation is null)
        {
            AddLine(_entry.Length > 0 ? EntryExpressionText : Format(operand), operand, TapeLineKind.Calculation);
            _accumulator = operand;
            _grandTotal += operand;
            _entry = string.Empty;
            _entryExpression = null;
            _entryFromGroup = false;
            _justEvaluated = true;
            return;
        }

        _accumulator = Apply(_accumulator, operation.Value, operand);
        _lastOperation = operation;
        _lastOperand = operandText;

        if (_entry.Length > 0)
        {
            _expression.Add(EntryExpressionText);
        }
        else if (_expression.Count == 0 || !IsOperatorToken(_expression[^1]))
        {
            // Repeated "=": append "op operand" after the previous result.
            _expression.Add(operation.Value.Symbol());
            _expression.Add(operandText);
        }
        else
        {
            _expression.Add(operandText);
        }

        AddLine(string.Join(" ", _expression), _accumulator, TapeLineKind.Calculation);
        _grandTotal += _accumulator;
        _pending = null;
        _entry = string.Empty;
        _entryExpression = null;
        _entryFromGroup = false;
        _justEvaluated = true;
    }

    public void PressPercent()
    {
        if (_entry.Length == 0)
        {
            if (_justEvaluated)
            {
                _accumulator /= 100m;
                AddLine($"{Format(_accumulator * 100m)} %", _accumulator, TapeLineKind.Calculation);
            }

            return;
        }

        decimal value = Parse(_entry);
        decimal percent = _pending is TapeOperation.Add or TapeOperation.Subtract
            ? _accumulator * value / 100m
            : value / 100m;

        _entry = FormatInput(percent);
        _entryExpression = null;
        _entryFromGroup = false;
    }

    public void PressSubtotal()
    {
        AddLine("Subtotal", _accumulator, TapeLineKind.Subtotal);
    }

    public void AddGrandTotal()
    {
        AddLine("Grand total", _grandTotal, TapeLineKind.GrandTotal);
    }

    public void AddMemo(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Memo text is required.", nameof(text));
        AddLine(text.Trim(), null, TapeLineKind.Memo);
    }

    private void ResetAfterResultIfNeeded()
    {
        if (!_justEvaluated)
            return;

        StartNewCalculation();
    }

    private void StartNewCalculation()
    {
        _justEvaluated = false;
        _accumulator = 0m;
        _pending = null;
        _lastOperation = null;
        _lastOperand = string.Empty;
        _expression.Clear();
        _entry = string.Empty;
        _entryExpression = null;
        _entryFromGroup = false;
    }

    private static decimal Apply(decimal left, TapeOperation operation, decimal right) => operation switch
    {
        TapeOperation.Add => left + right,
        TapeOperation.Subtract => left - right,
        TapeOperation.Multiply => left * right,
        TapeOperation.Divide => right == 0m ? throw new DivideByZeroException() : left / right,
        _ => throw new ArgumentOutOfRangeException(nameof(operation))
    };

    private void AddLine(string expression, decimal? result, TapeLineKind kind)
        => _lines.Add(new TapeLine(expression, result, kind));

    private static decimal Parse(string text) => decimal.Parse(
        text.TrimEnd('.'),
        System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint,
        System.Globalization.CultureInfo.InvariantCulture);

    private static bool IsOperatorToken(string token) => token is "+" or "-" or "*" or "/";

    /// <summary>Formats a number for display and for tape expressions (2 decimals, CalcTape default).</summary>
    public static string Format(decimal value)
        => Math.Round(value, 2, MidpointRounding.AwayFromZero)
            .ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    private static string FormatInput(decimal value)
        => value.ToString("0.##########", System.Globalization.CultureInfo.InvariantCulture);
}
