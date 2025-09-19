// See https://aka.ms/new-console-template for more information
using Parser.Tokenizer;

Console.WriteLine("Hello, World!");
var query = "SELECT * FROM t_users_t";
var tokens = Tokenizer.Process(query);

foreach (var token in tokens)
{
    Console.WriteLine(token);
}