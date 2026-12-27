using Core;
using Core.Analyzer;
using Core.Interpreter;
using Core.Lexer;
using Core.Models;
using Core.Reader;

FxtProcessor processor = new();

string input = "~n~ deneme";

FxtLexer lexer = new();
var tokens = lexer.Tokenize(input);

FxtInterpreter fxtInterpreter = new();

var list = fxtInterpreter.Interpret(tokens);

foreach(var token in tokens)
{
    Console.WriteLine($"Type: {token.Type}, Value: {token.Value}, RawValue: {token.RawValue}, Position: {token.Position}");
}