
using Core.Interpreter;

namespace Core.Models
{
    public class FxtEntry : FxtLine
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public List<FxtTextSegment> Segments { get; set; } = new();
    }
}