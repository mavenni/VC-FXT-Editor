using Core.Diagnostics;

namespace Core.Models
{
    public class FxtReadResult
    {
        public List<FxtEntry> Entries { get; set; } = new List<FxtEntry>();
        public List<FxtDiagnostic> Diagnostics { get; set; } = new List<FxtDiagnostic>();
    }
}