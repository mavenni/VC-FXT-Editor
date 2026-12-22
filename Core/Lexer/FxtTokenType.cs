using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Lexer
{
    public enum FxtTokenType
    {
        Text,
        Color,
        Control,
        Key,
        Placeholder,
        Formatting,
        Malformed,
        Unknown
    }
}