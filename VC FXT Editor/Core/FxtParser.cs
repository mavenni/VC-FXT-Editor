using System;
using System.Collections.Generic;

namespace VC_FXT_Editor.Core
{
    public class FxtParser
    {
        public FxtParseResult Parse(string content)
        {
            string[] rows = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            FxtParseResult result = new FxtParseResult();
            Dictionary<string, int> keyLines = new Dictionary<string, int>();

            int lineNum = 0;

            foreach(string raw in rows)
            {
                lineNum++;

                string row = raw.Trim();

                if (string.IsNullOrEmpty(row) ||
                    row.StartsWith(";") ||
                    row.StartsWith("#") ||
                    row.StartsWith("//"))
                {
                    result.Diagnostics.Add(new FxtDiagnostic
                    {
                        Severity = FxtDiagnosticSeverity.Info,
                        Message = "Comment line skipped.",
                        Line = lineNum,
                        Key = "COMMENT"
                    });
                    continue;
                }

                int firstIndex = raw.IndexOf(" ");

                if(firstIndex > 0)
                {
                    string key = raw.Substring(0, firstIndex).Trim();
                    string value = raw.Substring(firstIndex + 1).Trim();

                    if(keyLines.ContainsKey(key))
                    {
                        result.Diagnostics.Add(new FxtDiagnostic
                        {
                            Severity = FxtDiagnosticSeverity.Warning,
                            Message = $"Duplicate key '{key}'. Previous definition will be overwritten.",
                            Key = key,
                            Line = lineNum
                        });
                    } else
                    {
                        keyLines.Add(key, lineNum);
                    }

                        result.Entries.Add(new FxtEntry
                        {
                            Key = key,
                            Value = value
                        });
                }
            }

            return result;
        }
    }
}