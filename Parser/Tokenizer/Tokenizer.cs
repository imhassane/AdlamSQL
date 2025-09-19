using Parser.Exceptions;
using System.Text;

namespace Parser.Tokenizer;

public static class Tokenizer
{
    #region Methods

    /// <summary>
    /// Function that process a sql script to generate tokens
    /// </summary>
    /// <param name="content">SQL query</param>
    /// <returns>List of tokens</returns>
    public static IEnumerable<Token> Process(string content)
    {
        if (string.IsNullOrEmpty(content))
            yield return new Token { Type = EToken.End, Value = string.Empty };

        using var iter = content.GetEnumerator();
        var builder = new StringBuilder();
        var forbiddenStringValues = new char[] { '(', ')', '\n', '"', '\'', ' ' };

        while (iter.MoveNext())
        {
            builder.Clear();

            var token = iter.Current;

            if (char.IsLetter(token))
            {
                builder.Append(token);

                while (iter.MoveNext() && !forbiddenStringValues.Contains(iter.Current))
                    builder.Append(iter.Current);

                token = iter.Current;

                yield return GetTokenFromString(builder.ToString());
            }

            else if (char.IsDigit(token))
            {
                builder.Append(token);

                while (iter.MoveNext() && char.IsDigit(iter.Current))
                    builder.Append(iter.Current);

                token = iter.Current;

                yield return new Token { Type = EToken.Number, Value = builder.ToString() };
            }

            if (char.IsWhiteSpace(token))
            {
                continue;
            }

            else if (token == '*')
            {
                yield return GetTokenFromString("*");
            }

            else if (token == '"')
            {
                while (iter.MoveNext() && iter.Current != '"')
                    builder.Append(iter.Current);

                if (iter.Current != '\"')
                    throw new SyntaxException($"A closing quote is expected.");

                yield return GetTokenFromString(builder.ToString());
            }

            else if (token == '\'')
            {
                while (iter.MoveNext() && iter.Current != '\'')
                    builder.Append(iter.Current);

                if (iter.Current != '\'')
                    throw new SyntaxException($"A closing quote is expected.");

                yield return GetTokenFromString(builder.ToString());
            }

            else if (token == ',')
            {
                yield return GetTokenFromString(",");
            }

            else if (token == ';')
            {
                yield return GetTokenFromString(";");
            }

            else if (token == '\n')
            {
                yield return new Token { Type = EToken.NewLine, Value = string.Empty };
            }

            else if (token == '(')
            {
                yield return GetTokenFromString("(");
            }

            else if (token == ')')
            {
                yield return GetTokenFromString(")");
            }
        }
    }

    private static Token GetTokenFromString(string token)
    {
        if (string.IsNullOrEmpty(token))
            return new Token { Type = EToken.End, Value = string.Empty };

        var result = token.ToUpper();
        return result switch
        {
            "SELECT" => new Token { Type = EToken.Select, Value = string.Empty },
            "FROM" => new Token { Type = EToken.From, Value = string.Empty },
            "WHERE" => new Token { Type = EToken.Where, Value = string.Empty },
            "INSERT" => new Token { Type = EToken.Insert, Value = string.Empty },
            "INTO" => new Token { Type = EToken.Into, Value = string.Empty },
            "VALUES" => new Token { Type = EToken.Values, Value = string.Empty },
            "UPDATE" => new Token { Type = EToken.Update, Value = string.Empty },
            "SET" => new Token { Type = EToken.Set, Value = string.Empty },
            "DELETE" => new Token { Type = EToken.Delete, Value = string.Empty },
            "(" => new Token { Type = EToken.OParent, Value = string.Empty },
            ")" => new Token { Type = EToken.CParent, Value = string.Empty },
            "," => new Token { Type = EToken.Colon, Value = string.Empty },
            ";" => new Token { Type = EToken.SemiColon, Value = string.Empty },
            "*" => new Token { Type = EToken.All, Value = string.Empty },
            "=" => new Token { Type = EToken.Equal, Value = string.Empty },
            "!" => new Token { Type = EToken.Exclam, Value = string.Empty },
            "\n" => new Token { Type = EToken.NewLine, Value = string.Empty },
            _ => new Token { Type = EToken.String, Value = token },
        };
    }



    #endregion
}