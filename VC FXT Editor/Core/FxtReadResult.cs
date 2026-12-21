using System.Collections.Generic;

namespace VC_FXT_Editor.Core
{
    public class FxtReadResult
    {
        public List<FxtEntry> Entries { get; set; } = new List<FxtEntry>();
        public List<FxtDiagnostic> Diagnostics { get; set; } = new List<FxtDiagnostic>();
    }
}