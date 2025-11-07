namespace wc;

public readonly struct CountInfo
{
    public long ByteCount { get; init; }
    public long LineCount { get; init; }
    public long CharCount { get; init; }
    public long WordCount { get; init; }

    public CountInfo Add(CountInfo other)
    {
        return new CountInfo
        {
            ByteCount = ByteCount + other.ByteCount,
            LineCount = LineCount + other.LineCount,
            CharCount = CharCount + other.CharCount,
            WordCount = WordCount + other.WordCount
        };
    }
}