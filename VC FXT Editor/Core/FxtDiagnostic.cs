namespace VC_FXT_Editor.Core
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
        public string Message { get; set; }
        public int Line { get; set; }
        public string Key { get; set; }
    }
}