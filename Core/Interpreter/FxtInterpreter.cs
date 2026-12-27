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
            List<FxtTextSegment> segments = [];

            string currentColor = "default";
            bool isBold = false;
            bool isFlashing = false;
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
                            IsBold = isBold,
                            IsFlashing = isFlashing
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
                                Type = FxtSegmentType.Control,
                                Text = token.Value,
                                Color = isColorLocked ? "default" : currentColor,
                                IsBold = isBold,
                                IsFlashing = isFlashing
                            });

                            isKeyPending = false;
                        }

                        break;
                    case FxtTokenType.Placeholder:

                        switch(token.Value)
                        {
                            case "1":
                                segments.Add(new FxtTextSegment
                                {
                                    Type = FxtSegmentType.NumberPlaceholder,
                                    Text = token.RawValue,
                                    Color = isColorLocked ? "default" : currentColor,
                                    IsBold = isBold,
                                    IsFlashing = isFlashing
                                });
                                break;
                            case "a":
                                segments.Add(new FxtTextSegment
                                {
                                    Type = FxtSegmentType.StringPlaceholder,
                                    Text = token.RawValue,
                                    Color = isColorLocked ? "default" : currentColor,
                                    IsBold = isBold,
                                    IsFlashing = isFlashing
                                });
                                break;
                        }

                        break;
                    case FxtTokenType.Formatting:
                        switch (token.Value)
                        {
                            case "B":
                                isBold = !isBold;
                                break;
                            case "f":
                                isFlashing = !isFlashing;
                                break;
                            case "n":
                                segments.Add(new FxtTextSegment
                                {
                                    Type = FxtSegmentType.LineBreak,
                                    Text = "~n~",
                                    Color = isColorLocked ? "default" : currentColor,
                                    IsBold = isBold,
                                    IsFlashing = isFlashing
                                });
                                break;
                        }

                        break;
                    case FxtTokenType.Malformed:
                    case FxtTokenType.Unknown:
                        segments.Add(new FxtTextSegment
                        {
                            Text = token.RawValue,
                            Color = "default",
                            IsBold = false,
                            IsFlashing = false
                        });

                        break;
                }
            }

            return segments;
        }
    }
}
