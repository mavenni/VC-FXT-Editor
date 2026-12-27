using Core.Analyzer;
using Core.Interpreter;
using Core.Lexer;
using Core.Models;
using Core.Reader;

namespace Core
{
    public class FxtProcessor
    {
        private readonly FxtReader _reader;
        private readonly FxtLexer _lexer;
        private readonly FxtAnalyzer _analyzer;
        private readonly FxtInterpreter _interpreter;

        public FxtProcessor()
        {
            _reader = new FxtReader();
            _lexer = new FxtLexer();
            _analyzer = new FxtAnalyzer();
            _interpreter = new FxtInterpreter();
        }

        public FxtReadResult Process(string content)
        {
            FxtReadResult result = _reader.Read(content);

            foreach(FxtEntry entry in result.Entries)
            {
                List<FxtToken> tokens = _lexer.Tokenize(entry.Value);
                List<FxtDiagnostic> diagnostics = _analyzer.Analyze(tokens);

                entry.Segments = _interpreter.Interpret(tokens);

                foreach (FxtDiagnostic diagnostic in diagnostics)
                {
                    diagnostic.Line = entry.Line;
                    diagnostic.Key = entry.Key;

                    result.Diagnostics.Add(diagnostic);
                }
            }

            return result;
        }

        public List<FxtTextSegment> ProcessValue(string value)
        {
            List<FxtToken> tokens = _lexer.Tokenize(value);

            return _interpreter.Interpret(tokens);
        }
    }
}