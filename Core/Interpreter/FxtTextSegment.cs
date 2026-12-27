using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interpreter
{
    public enum FxtSegmentType
    {
        Text,
        Control,
        NumberPlaceholder,
        StringPlaceholder,
        LineBreak
    }
    public class FxtTextSegment
    {
        public FxtSegmentType Type { get; set; } = FxtSegmentType.Text;
        public string Text { get; set; }
        public string Color { get; set; }
        public bool IsBold { get; set; }
        public bool IsFlashing { get; set; }
    }
}