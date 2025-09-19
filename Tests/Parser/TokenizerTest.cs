using Parser.Tokenizer;

namespace Tests.Parser;

public class TokenizerTest
{
    [Test]
    public void Test_SelectAll_Ok()
    {
        var query = "SELECT * FROM t_users_t";
        var result = Tokenizer.Process(query);
        var expected = new List<Token> {
            new() { Type = EToken.Select, Value = string.Empty },
            new() { Type = EToken.All, Value = string.Empty },
            new() { Type = EToken.From, Value = string.Empty },
            new() { Type = EToken.String, Value = string.Empty },
        };

        Assert.That(Enumerable.SequenceEqual(expected.Select(x => x.Type), result.Select(x => x.Type)));
    }

    [Test]
    public void Test_Insert_Ok()
    {
        var query = "INSERT INTO t_users_usr (id) VALUES (1)";
        var result = Tokenizer.Process(query).ToList();
        var expected = new List<Token>
        {
            new() { Type = EToken.Insert, Value = string.Empty },
            new() { Type = EToken.Into, Value = string.Empty },
            new() { Type = EToken.String, Value = string.Empty },
            new() { Type = EToken.OParent, Value = string.Empty },
            new() { Type = EToken.String, Value = string.Empty },
            new() { Type = EToken.CParent, Value = string.Empty },
            new() { Type = EToken.Values, Value = string.Empty },
            new() { Type = EToken.OParent, Value = string.Empty },
            new() { Type = EToken.Number, Value =  string.Empty },
            new() { Type = EToken.CParent, Value = string.Empty },
        };

        Assert.That(Enumerable.SequenceEqual(expected.Select(x => x.Type), result.Select(x => x.Type)));
    }
}