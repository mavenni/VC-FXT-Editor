using Core.Models;
using Core.Diagnostics;

namespace Core.Reader
{
    public class FxtReader
    {
        public FxtReadResult Read(string content)
        {
            string[] rows = content.Split(
                new[] { "\r\n", "\r", "\n" },
                StringSplitOptions.None
            );

            FxtReadResult result = new FxtReadResult();
            Dictionary<string, int> keyLines = new Dictionary<string, int>();

            int lineNum = 0;

            foreach(string raw in rows)
            {
                lineNum++;

                string row = raw.Trim();

                if(string.IsNullOrEmpty(row))
                {
                    continue;
                }

                if (row.StartsWith(";") ||
                    row.StartsWith("#") ||
                    row.StartsWith("//"))
                {
                    continue;
                }

                int firstIndex = row.IndexOfAny(new[] { ' ', '\t'});

                string key, value;

                if(firstIndex == -1)
                {
                    key = row;
                    value = "";

                    result.Diagnostics.Add(new FxtDiagnostic
                    {
                        Severity = FxtDiagnosticSeverity.Warning,
                        Message = $"Key '{key}' has no associated text value.",
                        Key = key,
                        Line = lineNum
                    });
                } else
                {
                    key = row.Substring(0, firstIndex);
                    value = row.Substring(firstIndex + 1).Trim();
                }

                if(key.Length > 7)
                {
                    result.Diagnostics.Add(new FxtDiagnostic
                    {
                        Severity = FxtDiagnosticSeverity.Error,
                        Message = $"Key '{key}' exceeds the maximum length of 7 characters.",
                        Key = key,
                        Line = lineNum
                    });
                }

                if(keyLines.TryGetValue(key, out int previousLine))
                {
                    result.Diagnostics.Add(new FxtDiagnostic
                    {
                        Severity = FxtDiagnosticSeverity.Warning,
                        Message = $"Duplicate key '{key}'. Previous definition at line {previousLine}.",
                        Key = key,
                        Line = lineNum
                    });
                } else
                {
                    keyLines.Add(key, lineNum);
                }

                if (key.Any(char.IsLower))
                {
                    result.Diagnostics.Add(new FxtDiagnostic
                    {
                        Severity = FxtDiagnosticSeverity.Info,
                        Message = $"Key '{key}' contains lowercase letters. Uppercase is the convention.",
                        Key = key,
                        Line = lineNum
                    });
                }

                result.Entries.Add(new FxtEntry
                {
                    Key = key,
                    Value = value
                });
            }

            return result;
        }
    }
}