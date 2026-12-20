using System.Collections.Generic;

namespace VC_FXT_Editor.Core
{
    public class FxtParseResult
    {
        public List<FxtEntry> Entries { get; set; } = new List<FxtEntry>();
        public List<FxtDiagnostic> Diagnostics { get; set; } = new List<FxtDiagnostic>();
    }
}