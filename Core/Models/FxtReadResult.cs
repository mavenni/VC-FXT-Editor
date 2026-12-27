namespace Core.Models
{
    public class FxtReadResult
    {
        public List<FxtLine> Lines { get; set; } = [];
        public IEnumerable<FxtEntry> Entries => Lines.OfType<FxtEntry>();
        public List<FxtDiagnostic> Diagnostics { get; set; } = [];
    }
}