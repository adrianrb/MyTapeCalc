namespace CalcTape.Core;

public enum TapeOperation
{
    Add,
    Subtract,
    Multiply,
    Divide
}

public enum TapeLineKind
{
    Calculation,
    Subtotal,
    GrandTotal,
    Memo
}

public sealed record TapeLine(string Expression, decimal? Result, TapeLineKind Kind);

public static class TapeOperationExtensions
{
    public static string Symbol(this TapeOperation op) => op switch
    {
        TapeOperation.Add => "+",
        TapeOperation.Subtract => "-",
        TapeOperation.Multiply => "*",
        TapeOperation.Divide => "/",
        _ => "?"
    };
}
