namespace Core.Diagnostics
{
    public enum FxtDiagnosticSeverity
    {
        Warning,
        Error,
        Info
    }
    public class FxtDiagnostic
    {
        public FxtDiagnosticSeverity Severity { get; set; }
        public string Message { get; set; } = string.Empty;
        public int Line { get; set; }
        public int Position { get; set; }
        public string Key { get; set; } = string.Empty;
    }
}