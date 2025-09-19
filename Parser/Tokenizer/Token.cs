namespace Parser.Tokenizer;

public class Token
{
    #region Properties

    public required EToken Type { get; init; }
    public required string Value { get; set; }

    #endregion

    #region Overrides

    public override string ToString()
    {
        return $"{Type}{(string.IsNullOrEmpty(Value) ? string.Empty : $"({Value})")}";
    }

    #endregion
}