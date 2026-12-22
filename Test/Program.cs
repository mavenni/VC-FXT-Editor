using Core.Lexer;
using Core.Interpreter;

FxtLexer lexer = new();
FxtInterpreter interpreter = new();

string input = "Press ~k~ to fire.";

List<FxtToken> tokens = lexer.Tokenize(input);
List<FxtTextSegment> segments = interpreter.Interpret(tokens);

foreach (FxtTextSegment segment in segments)
{
    Console.WriteLine($"Text: [{segment.Text}] | Color: {segment.Color} | IsBold: {segment.IsBold}");
}