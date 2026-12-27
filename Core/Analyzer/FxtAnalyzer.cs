using Core.Lexer;
using Core.Models;

namespace Core.Analyzer
{
    public class FxtAnalyzer
    {
        public List<FxtDiagnostic> Analyze(List<FxtToken> tokens)
        {
            List<FxtDiagnostic> diagnostics = new();
            int formattingCount = 0;
            bool hasColorLock = tokens.Any(t =>
    t.Type == FxtTokenType.Color && t.Value == "l");

            bool hasOtherColors = tokens.Any(t =>
                t.Type == FxtTokenType.Color && t.Value != "l");



            for (int i = 0; i < tokens.Count; i++)
            {
                FxtToken token = tokens[i];

                if (token.Type == FxtTokenType.Unknown)
                {
                    diagnostics.Add(new FxtDiagnostic
                    {
                        Severity = FxtDiagnosticSeverity.Warning,
                        Message = $"Unknown token: {token.RawValue}",
                        Position = token.Position
                    });
                }
                else if (token.Type == FxtTokenType.Malformed)
                {
                    diagnostics.Add(new FxtDiagnostic
                    {
                        Severity = FxtDiagnosticSeverity.Error,
                        Message = $"Malformed token: {token.RawValue}",
                        Position = token.Position
                    });
                }
                else if (token.Type == FxtTokenType.Key)
                {
                    if (i + 1 >= tokens.Count ||
                        tokens[i + 1].Type != FxtTokenType.Control)
                    {
                        diagnostics.Add(new FxtDiagnostic
                        {
                            Severity = FxtDiagnosticSeverity.Warning,
                            Message = "Key token is not followed by a control token.",
                            Position = token.Position
                        });
                    }
                }
                else if (token.Type == FxtTokenType.Formatting)
                {
                    formattingCount++;
                }
            }

            if (formattingCount % 2 != 0)
            {
                diagnostics.Add(new FxtDiagnostic
                {
                    Severity = FxtDiagnosticSeverity.Warning,
                    Message = "Unmatched formatting token.",
                    Position = tokens.Last(t => t.Type == FxtTokenType.Formatting).Position
                });
            }

            if (hasColorLock && hasOtherColors)
            {
                diagnostics.Add(new FxtDiagnostic
                {
                    Severity = FxtDiagnosticSeverity.Warning,
                    Message = "Color codes are ignored because ~l~ disables color formatting.",
                    Position = tokens.First(t =>
                        t.Type == FxtTokenType.Color && t.Value != "l").Position
                });
            }

            return diagnostics;
        }
    }
}