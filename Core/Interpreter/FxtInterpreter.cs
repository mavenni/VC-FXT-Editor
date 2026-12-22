using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Lexer;

namespace Core.Interpreter
{
    public class FxtInterpreter
    {
        public List<FxtTextSegment> Interpret(List<FxtToken> tokens)
        {
            List<FxtTextSegment> segments = new List<FxtTextSegment>();

            string currentColor = "default";
            bool isBold = false;
            bool isColorLocked = tokens.Any(tkn =>
            tkn.Type == FxtTokenType.Color && tkn.Value == "l");
            bool isKeyPending = false;

            foreach(FxtToken token in tokens)
            {
                switch (token.Type)
                {
                    case FxtTokenType.Text:
                        if (isKeyPending)
                        {
                            isKeyPending = false;
                        }

                        segments.Add(new FxtTextSegment
                        {
                            Text = token.Value,
                            Color = isColorLocked ? "default" : currentColor,
                            IsBold = isBold
                        });

                        break;

                    case FxtTokenType.Color:
                        if(!isColorLocked)
                            currentColor = token.Value;

                        break;
                    case FxtTokenType.Key:
                        isKeyPending = true;
                        break;
                    case FxtTokenType.Control:
                        if (isKeyPending)
                        {
                            segments.Add(new FxtTextSegment
                            {
                                Text = token.Value,
                                Color = isColorLocked ? "default" : currentColor,
                                IsBold = isBold
                            });

                            isKeyPending = false;
                        }

                        break;
                    case FxtTokenType.Placeholder:
                        segments.Add(new FxtTextSegment
                        {
                            Text = token.RawValue,
                            Color = isColorLocked ? "default" : currentColor,
                            IsBold = isBold
                        });

                        break;
                    case FxtTokenType.Formatting:
                        isBold = !isBold;

                        break;
                    case FxtTokenType.Malformed:
                    case FxtTokenType.Unknown:
                        segments.Add(new FxtTextSegment
                        {
                            Text = token.RawValue,
                            Color = "default",
                            IsBold = false
                        });

                        break;
                }
            }

            return segments;
        }
    }
}
