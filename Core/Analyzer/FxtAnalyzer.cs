using Core.Lexer;
using Core.Models;

namespace Core.Analyzer
{
    public class FxtAnalyzer
    {
        public List<FxtDiagnostic> Analyze(List<FxtToken> tokens)
        {
            List<FxtDiagnostic> diagnostics = new();
            int boldCount = 0;
            int flashCount = 0;
            bool hasColorLock = tokens.Any(t =>
    t.Type == FxtTokenType.Color && t.Value == "l");

            bool hasOtherColors = tokens.Any(t =>
                t.Type == FxtTokenType.Color && t.Value != "l");

            FxtToken? numberPlaceholder = tokens.FirstOrDefault(t => t.Type == FxtTokenType.Placeholder && t.Value == "1");
            FxtToken? stringPlaceholder = tokens.FirstOrDefault(t => t.Type == FxtTokenType.Placeholder && t.Value == "a");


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
                    if (token.Value == "B") boldCount++;
                    else if (token.Value == "f") flashCount++;
                }
            }

            if (boldCount % 2 != 0)
            {
                diagnostics.Add(new FxtDiagnostic
                {
                    Severity = FxtDiagnosticSeverity.Warning,
                    Message = "~B~ is not closed. Text after it stays bold.",
                    Position = tokens.Last(t => t.Type == FxtTokenType.Formatting && t.Value == "B").Position
                });
            }

            if (flashCount % 2 != 0)
            {
                diagnostics.Add(new FxtDiagnostic
                {
                    Severity = FxtDiagnosticSeverity.Warning,
                    Message = "~f~ is not closed. All following lines may keep flashing.",
                    Position = tokens.Last(t => t.Type == FxtTokenType.Formatting && t.Value == "f").Position
                });
            }

            if(tokens.Count > 1 && tokens.Any(t => t.Type == FxtTokenType.Formatting && t.Value == "n"))
            {
                diagnostics.Add(new FxtDiagnostic
                {
                    Severity = FxtDiagnosticSeverity.Warning,
                    Message = "~n~ only breaks lines in the Japanese version.",
                    Position = tokens.First(t => t.Type == FxtTokenType.Formatting && t.Value == "n").Position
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

            if(numberPlaceholder != null && stringPlaceholder != null)
            {
                diagnostics.Add(new FxtDiagnostic
                {
                    Severity = FxtDiagnosticSeverity.Warning,
                    Message = "~1~ and ~a~ cannot be filled by the same opcode.",
                    Position = Math.Max(numberPlaceholder.Position, stringPlaceholder.Position)
                });
            }

            return diagnostics;
        }
    }
}