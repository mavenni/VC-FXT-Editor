namespace Core.Lexer
{
    public class FxtToken
    {
        public FxtTokenType Type { get; set; }
        public string Value { get; set; }
        public string RawValue { get; set; }
        public int Position { get; set; }
    }
}