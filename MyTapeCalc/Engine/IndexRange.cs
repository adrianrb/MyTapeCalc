namespace System;

/// <summary>
/// Polyfill for the index-from-end operator (<c>^</c>) when targeting .NET Framework,
/// where <see cref="Index"/> is not part of the BCL.
/// </summary>
public readonly struct Index : IEquatable<Index>
{
    private readonly int _value;

    public Index(int value, bool fromEnd = false)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value));

        _value = fromEnd ? ~value : value;
    }

    private Index(int value) => _value = value;

    public static Index Start => new(0);

    public static Index End => new(~0);

    public int Value => _value < 0 ? ~_value : _value;

    public bool IsFromEnd => _value < 0;

    public int GetOffset(int length)
    {
        int offset = _value;
        if (IsFromEnd)
            offset += length + 1;

        return offset;
    }

    public bool Equals(Index other) => _value == other._value;

    public override bool Equals(object? obj) => obj is Index other && Equals(other);

    public override int GetHashCode() => _value;

    public static implicit operator Index(int value) => new(value);

    public override string ToString() => IsFromEnd ? "^" + Value.ToString() : Value.ToString();
}

/// <summary>
/// Polyfill for the range operator (<c>..</c>) when targeting .NET Framework,
/// where <see cref="Range"/> is not part of the BCL.
/// </summary>
public readonly struct Range : IEquatable<Range>
{
    public Range(Index start, Index end)
    {
        Start = start;
        End = end;
    }

    public Index Start { get; }

    public Index End { get; }

    public static Range All => new(Index.Start, Index.End);

    public (int Offset, int Length) GetOffsetAndLength(int length)
    {
        int start = Start.GetOffset(length);
        int end = End.GetOffset(length);

        if ((uint)end > (uint)length || (uint)start > (uint)end)
            throw new ArgumentOutOfRangeException(nameof(length));

        return (start, end - start);
    }

    public bool Equals(Range other) => Start.Equals(other.Start) && End.Equals(other.End);

    public override bool Equals(object? obj) => obj is Range other && Equals(other);

    public override int GetHashCode() => Start.GetHashCode() * 397 ^ End.GetHashCode();

    public override string ToString() => Start + ".." + End;
}
