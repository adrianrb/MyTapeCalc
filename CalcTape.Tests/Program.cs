using CalcTape.Core;

namespace CalcTape.Tests;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    private static int Main()
    {
        EngineBasics();
        Chaining();
        OperatorReplacement();
        Percent();
        RepeatEquals();
        GrandTotal();
        TapeLines();
        InputGuards();
        BackspaceOperator();
        Scenarios();
        Parentheses();
        ExpressionInvariants();

        Console.WriteLine();
        Console.WriteLine($"{_passed} passed, {_failed} failed");
        return _failed == 0 ? 0 : 1;
    }

    private static void EngineBasics()
    {
        var e = new CalcTapeEngine();
        Type(e, "12");
        e.PressOperator(TapeOperation.Add);
        Type(e, "8");
        e.PressEquals();

        Equal("12+8 result", 20m, e.Accumulator);
        Equal("12+8 lines", 2, e.Lines.Count);
        Equal("12+8 expression", "12 + 8", e.Lines[^1].Expression);
        Equal("12+8 formatted", "20.00", CalcTapeEngine.Format(e.Lines[^1].Result!.Value));
        Equal("just evaluated", true, e.JustEvaluated);
    }

    private static void Chaining()
    {
        var e = new CalcTapeEngine();
        Type(e, "2");
        e.PressOperator(TapeOperation.Add);
        Type(e, "3");
        e.PressOperator(TapeOperation.Multiply);
        Type(e, "4");
        e.PressEquals();

        Equal("left-to-right chain", 20m, e.Accumulator);
        Equal("chain line count", 3, e.Lines.Count);

        var d = new CalcTapeEngine();
        Type(d, "1.5");
        d.PressOperator(TapeOperation.Add);
        Type(d, "2.25");
        d.PressEquals();
        Equal("decimal add", 3.75m, d.Accumulator);

        var div = new CalcTapeEngine();
        Type(div, "10");
        div.PressOperator(TapeOperation.Divide);
        Type(div, "3");
        div.PressEquals();
        Equal("division formatted", "3.33", CalcTapeEngine.Format(div.Accumulator));
    }

    private static void OperatorReplacement()
    {
        var e = new CalcTapeEngine();
        Type(e, "5");
        e.PressOperator(TapeOperation.Add);
        e.PressOperator(TapeOperation.Subtract);
        Type(e, "3");
        e.PressEquals();

        Equal("operator replaced", 2m, e.Accumulator);
    }

    private static void Percent()
    {
        var add = new CalcTapeEngine();
        Type(add, "200");
        add.PressOperator(TapeOperation.Add);
        Type(add, "10");
        add.PressPercent();
        add.PressEquals();
        Equal("200 + 10%", 220m, add.Accumulator);
        Equal("percent expression", "200 + 20", add.Lines[^1].Expression);

        var mul = new CalcTapeEngine();
        Type(mul, "50");
        mul.PressOperator(TapeOperation.Multiply);
        Type(mul, "10");
        mul.PressPercent();
        mul.PressEquals();
        Equal("50 * 10%", 5m, mul.Accumulator);
    }

    private static void RepeatEquals()
    {
        var e = new CalcTapeEngine();
        Type(e, "2");
        e.PressOperator(TapeOperation.Add);
        Type(e, "3");
        e.PressEquals();
        e.PressEquals();

        Equal("repeat equals", 8m, e.Accumulator);

        var d = new CalcTapeEngine();
        Type(d, "8");
        d.PressEquals();
        d.PressEquals();
        Equal("equals without operator", 8m, d.Accumulator);
    }

    private static void GrandTotal()
    {
        var e = new CalcTapeEngine();
        Type(e, "2");
        e.PressOperator(TapeOperation.Add);
        Type(e, "3");
        e.PressEquals();
        Type(e, "4");
        e.PressOperator(TapeOperation.Add);
        Type(e, "5");
        e.PressEquals();

        Equal("grand total", 14m, e.GrandTotal);
        e.AddGrandTotal();
        Equal("grand total line", TapeLineKind.GrandTotal, e.Lines[^1].Kind);
    }

    private static void TapeLines()
    {
        var e = new CalcTapeEngine();
        Type(e, "7");
        e.PressOperator(TapeOperation.Multiply);
        Type(e, "6");
        e.PressEquals();
        e.PressSubtotal();
        e.AddMemo("  note  ");

        Equal("memo trimmed", "note", e.Lines[^1].Expression);
        Equal("memo has no result", null, e.Lines[^1].Result);
        Equal("subtotal kind", TapeLineKind.Subtotal, e.Lines[^2].Kind);
        Equal("subtotal result", 42m, e.Lines[^2].Result!.Value);
    }

    private static void InputGuards()
    {
        var e = new CalcTapeEngine();
        Type(e, "123");
        e.Backspace();
        Equal("backspace", "12", e.Display);

        e.ToggleSign();
        Equal("toggle sign", "-12", e.Display);
        e.ToggleSign();
        Equal("toggle sign back", "12", e.Display);

        e.InputDecimalSeparator();
        e.InputDecimalSeparator();
        Equal("single decimal separator", "12.", e.Display);

        Type(e, "3456789012345678901234567890");
        Equal("digit cap", 16, e.Display.Count(char.IsDigit));

        e.ClearEntry();
        Equal("clear entry", "0", e.Display);

        var div = new CalcTapeEngine();
        Type(div, "1");
        div.PressOperator(TapeOperation.Divide);
        Type(div, "0");
        Throws<DivideByZeroException>("divide by zero", div.PressEquals);

        var fresh = new CalcTapeEngine();
        Type(fresh, "9");
        fresh.PressOperator(TapeOperation.Add);
        Type(fresh, "1");
        fresh.PressEquals();
        Type(fresh, "5");
        Equal("typing after result starts fresh", "5", fresh.Display);
        Equal("fresh accumulator", 0m, fresh.Accumulator);

        fresh.ClearAll();
        Equal("clear all lines", 0, fresh.Lines.Count);
        Equal("clear all display", "0", fresh.Display);

        Equal("format keeps two decimals", "3.50", CalcTapeEngine.Format(3.5m));
        Equal("format rounds to two decimals", "0.13", CalcTapeEngine.Format(0.125m));
    }

    private static void BackspaceOperator()
    {
        var e = new CalcTapeEngine();
        Type(e, "12");
        e.PressOperator(TapeOperation.Add);
        Equal("pending operator recorded", TapeOperation.Add, e.PendingOperation);
        Equal("expression before backspace", "12 +", e.Expression);

        e.Backspace();
        Equal("pending operator removed", null, e.PendingOperation);
        Equal("operator removed from expression", "12", e.Expression);
        Equal("operator removed from tape", "12", e.Lines[^1].Expression);
        Equal("value kept after operator backspace", 12m, e.Accumulator);

        // A chained operator is removed the same way.
        var chain = new CalcTapeEngine();
        Type(chain, "5");
        chain.PressOperator(TapeOperation.Add);
        Type(chain, "3");
        chain.PressOperator(TapeOperation.Multiply);
        Equal("chain expression before backspace", "5 + 3 *", chain.Expression);
        chain.Backspace();
        Equal("chain operator removed", "5 + 3", chain.Expression);
        Equal("chain pending cleared", null, chain.PendingOperation);
        Equal("chain tape keeps result", "5 + 3", chain.Lines[^1].Expression);

        // With an operand being typed, Backspace still removes digits first.
        var typed = new CalcTapeEngine();
        Type(typed, "12");
        typed.PressOperator(TapeOperation.Add);
        Type(typed, "34");
        typed.Backspace();
        Equal("digit backspace with pending operator", "3", typed.Display);
        Equal("pending operator survives digit backspace", TapeOperation.Add, typed.PendingOperation);
    }

    private static void Scenarios()
    {
        // The reported flow: 4 * 5 = then + 13 = must be 33.
        var chained = Run("4*5=+13=");
        Result("4*5=+13=", 33m, chained);
        Equal("chain-after-equals line count", 4, chained.Lines.Count);
        Equal("chain-after-equals line 0", "4 *", chained.Lines[0].Expression);
        Equal("chain-after-equals line 1", "4 * 5", chained.Lines[1].Expression);
        Equal("chain-after-equals line 2", "20.00 +", chained.Lines[2].Expression);
        Equal("chain-after-equals line 3", "20.00 + 13", chained.Lines[3].Expression);
        Equal("chain-after-equals line 3 result", 33m, chained.Lines[3].Result!.Value);

        Result("2+3+4=", 9m, Run("2+3+4="));
        Result("100-20*5/2=", 200m, Run("100-20*5/2="));
        Result("2*3=*4=", 24m, Run("2*3=*4="));
        Result("10/3*3=", 10m, Run("10/3*3="));
        Result("0.1+0.2=", 0.3m, Run("0.1+0.2="));
        Result("5-8=", -3m, Run("5-8="));
        Result("0.5*4=", 2m, Run("0.5*4="));
        Result("8+2-3*4/2=", 14m, Run("8+2-3*4/2="));

        // Consecutive operators replace the pending one (never "**" or "++").
        Result("2++3=", 5m, Run("2++3="));
        Result("2**3=", 6m, Run("2**3="));
        Result("2+-3=", -1m, Run("2+-3="));
        Equal("no duplicated operator", "2 * 3", Run("2**3=").Lines[^1].Expression);
        Equal("no duplicated plus", "2 + 3", Run("2++3=").Lines[^1].Expression);
        Equal("replaced operator updates the tape line", "2 -", Run("2+-3=").Lines[0].Expression);

        // Repeated equals repeats the last operation and keeps a clean expression.
        Result("2+3==", 8m, Run("2+3=="));
        Result("2*3==", 18m, Run("2*3=="));
        Equal("repeat add expression", "2 + 3 + 3", Run("2+3==").Lines[^1].Expression);
        Equal("repeat multiply expression", "2 * 3 * 3", Run("2*3==").Lines[^1].Expression);

        // Continuation with a different operator.
        Result("4*5=+-13=", 7m, Run("4*5=+-13="));
        Result("10-3=-2=", 5m, Run("10-3=-2="));
        Result("12/4=*3=", 9m, Run("12/4=*3="));

        // Operators typed before any number are ignored, not applied to garbage.
        Result("+5=", 5m, Run("+5="));
        Result("*5=", 5m, Run("*5="));
        Equal("equals on fresh tape adds no line", 0, Run("=").Lines.Count);

        // Percent variants.
        Result("200+10%=", 220m, Run("200+10%="));
        Result("200-10%=", 180m, Run("200-10%="));
        Result("200*10%=", 20m, Run("200*10%="));
        Result("200/10%=", 2000m, Run("200/10%="));
        Result("50+50%=", 75m, Run("50+50%="));
        Result("100-25%=", 75m, Run("100-25%="));

        // Every operator typed must appear in the final tape expression.
        var mixed = Run("8+2-3*4/2=");
        foreach (string symbol in new[] { "+", "-", "*", "/" })
            Equal($"operator {symbol} registered", true, mixed.Lines[^1].Expression.Contains(symbol));
        Equal("one line per operator", 5, mixed.Lines.Count);
    }

    private static void Parentheses()
    {
        Result("(2+3)*4=", 20m, Run("(2+3)*4="));
        Result("2*(3+4)=", 14m, Run("2*(3+4)="));
        Result("(2+3)*(4+5)=", 45m, Run("(2+3)*(4+5)="));
        Result("2*(3+(4*5))=", 46m, Run("2*(3+(4*5))="));
        Result("(10-4)/2=", 3m, Run("(10-4)/2="));
        Result("((2+3))=", 5m, Run("((2+3))="));
        Result("(2+3)=", 5m, Run("(2+3)="));
        Result("(2+3=", 5m, Run("(2+3="));
        Result("2(3+4)=", 14m, Run("2(3+4)="));
        Result("2*(3+4)*5=", 70m, Run("2*(3+4)*5="));
        Result("(200+10%)=", 220m, Run("(200+10%)="));
        Result("(1+2)*(3+4)=", 21m, Run("(1+2)*(3+4)="));
        Result("() 5=", 5m, Run("()5="));
        Result(") 5=", 5m, Run(")5="));

        Equal("group expression", "(2 + 3)", Run("(2+3)=").Lines[^1].Expression);
        Equal("group in expression", "2 * (3 + 4)", Run("2*(3+4)=").Lines[^1].Expression);
        Equal("nested group expression", "((2 + 3) + 4)", Run("((2+3)+4)=").Lines[^1].Expression);
        Equal("group result line", 20m, Run("(2+3)*4=").Lines[^1].Result!.Value);

        var div = new CalcTapeEngine();
        div.OpenParenthesis();
        div.InputDigit('1');
        div.PressOperator(TapeOperation.Divide);
        div.InputDigit('0');
        Throws<DivideByZeroException>("division by zero inside group", () => div.CloseParenthesis());
    }

    private static void ExpressionInvariants()
    {
        string[] scripts =
        {
            "4*5=+13=", "2+3+4=", "2++3=", "2**3=", "2+3==", "2*3==",
            "4*5=+-13=", "100-20*5/2=", "8+2-3*4/2=", "200+10%=", "10/3*3=",
            "(2+3)*4=", "2*(3+(4*5))=", "((2+3)+4)=", "2(3+4)="
        };

        foreach (string script in scripts)
        {
            foreach (TapeLine line in Run(script).Lines.Where(l => l.Kind == TapeLineKind.Calculation))
                ValidateExpression($"{script} -> '{line.Expression}'", line.Expression);
        }
    }

    private static void ValidateExpression(string name, string expression)
    {
        int depth = 0;
        foreach (char c in expression)
        {
            if (c == '(') depth++;
            if (c == ')') depth--;
            Equal($"{name}: balanced parentheses", true, depth >= 0);
        }
        Equal($"{name}: parentheses closed", 0, depth);
        Equal($"{name}: no duplicate operators", false,
            expression.Contains("++") || expression.Contains("--") || expression.Contains("**") || expression.Contains("//"));

        string[] tokens = expression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        Equal($"{name}: tokens present", true, tokens.Length > 0);

        for (int i = 0; i < tokens.Length; i++)
        {
            bool isOperator = tokens[i] is "+" or "-" or "*" or "/";
            if (isOperator)
            {
                Equal($"{name}: operator not at position 0", true, i > 0);
                Equal($"{name}: no adjacent operators", false, tokens[i - 1] is "+" or "-" or "*" or "/");
            }
            else
            {
                string operand = tokens[i].Trim('(', ')');
                if (operand.Length == 0)
                    continue;

                Equal($"{name}: operand parses '{operand}'", true,
                    decimal.TryParse(operand, System.Globalization.NumberStyles.Number,
                        System.Globalization.CultureInfo.InvariantCulture, out _));
            }
        }
    }

    private static CalcTapeEngine Run(string script)
    {
        var engine = new CalcTapeEngine();
        foreach (char c in script)
        {
            switch (c)
            {
                case >= '0' and <= '9': engine.InputDigit(c); break;
                case '.': engine.InputDecimalSeparator(); break;
                case '+': engine.PressOperator(TapeOperation.Add); break;
                case '-': engine.PressOperator(TapeOperation.Subtract); break;
                case '*': engine.PressOperator(TapeOperation.Multiply); break;
                case '/': engine.PressOperator(TapeOperation.Divide); break;
                case '%': engine.PressPercent(); break;
                case '(': engine.OpenParenthesis(); break;
                case ')': engine.CloseParenthesis(); break;
                case '=': engine.PressEquals(); break;
                default: throw new ArgumentException($"unsupported script char '{c}'");
            }
        }

        return engine;
    }

    private static void Result(string name, decimal expected, CalcTapeEngine engine)
        => Equal(name, expected, engine.Accumulator);

    private static void Type(CalcTapeEngine engine, string text)
    {
        foreach (char c in text)
        {
            if (c == '.')
                engine.InputDecimalSeparator();
            else
                engine.InputDigit(c);
        }
    }

    private static void Equal(string name, object? expected, object? actual)
    {
        if (Equals(expected, actual))
        {
            _passed++;
            return;
        }

        _failed++;
        Console.WriteLine($"FAIL: {name} (expected {expected}, got {actual})");
    }

    private static void Throws<TException>(string name, Action action) where TException : Exception
    {
        try
        {
            action();
            _failed++;
            Console.WriteLine($"FAIL: {name} (no exception)");
        }
        catch (TException)
        {
            _passed++;
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"FAIL: {name} (unexpected {ex.GetType().Name})");
        }
    }
}
