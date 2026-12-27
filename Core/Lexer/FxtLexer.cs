using System.Collections.Generic;
using System.Text;

namespace Core.Lexer
{
    public class FxtLexer
    {
        public List<FxtToken> Tokenize(string content)
        {
            List<FxtToken> tokens = new List<FxtToken>();
            StringBuilder textBuffer = new StringBuilder();
            int textStartPosition = 0;

            for (int i = 0; i < content.Length; i++)
            {
                if (content[i] == '~')
                {
                    if(textBuffer.Length > 0)
                    {
                        tokens.Add(new FxtToken
                        {
                            Type = FxtTokenType.Text,
                            Value = textBuffer.ToString(),
                            RawValue = textBuffer.ToString(),
                            Position = textStartPosition
                        });

                        textBuffer.Clear();
                    }

                    if(i + 2 < content.Length &&
                        content[i + 2] == '~')
                    {
                        string tokenValue = content[i + 1].ToString();

                        FxtTokenType tokenType;

                        if (tokenValue == "k")
                            tokenType = FxtTokenType.Key;
                        else if (tokenValue == "1")
                            tokenType = FxtTokenType.Placeholder;
                        else if (tokenValue == "a")
                            tokenType = FxtTokenType.Placeholder;
                        else if (FxtTokenDefinitions.ColorCodes.Contains(tokenValue))
                            tokenType = FxtTokenType.Color;
                        else if (FxtTokenDefinitions.FormattingCodes.Contains(tokenValue))
                            tokenType = FxtTokenType.Formatting;
                        else
                            tokenType = FxtTokenType.Unknown;

                        tokens.Add(new FxtToken
                        {
                            Type = tokenType,
                            Value = tokenValue,
                            RawValue = content.Substring(i, 3),
                            Position = i
                        });

                        i += 2;
                        textStartPosition = i + 1;
                    } else
                    {
                        int closingIndex = content.IndexOf('~', i + 1);

                        if (closingIndex != -1)
                        {
                            string tokenValue = content.Substring(
                                i + 1,
                                closingIndex - i - 1
                            );

                            FxtTokenType tokenType;

                            if (FxtTokenDefinitions.ControlCodes.Contains(tokenValue))
                                tokenType = FxtTokenType.Control;
                            else
                                tokenType = FxtTokenType.Unknown;

                            tokens.Add(new FxtToken
                            {
                                Type = tokenType,
                                Value = tokenValue,
                                RawValue = content.Substring(i, closingIndex - i + 1),
                                Position = i
                            });

                            i = closingIndex;
                            textStartPosition = i + 1;
                        } else
                        {
                            tokens.Add(new FxtToken
                            {
                                Type = FxtTokenType.Malformed,
                                Value = content.Substring(i),
                                RawValue = content.Substring(i),
                                Position = i
                            });

                            break;
                        }
                    }
                } else
                {
                    textBuffer.Append(content[i]);
                }
            }

            if (textBuffer.Length > 0)
            {
                tokens.Add(new FxtToken
                {
                    Type = FxtTokenType.Text,
                    Value = textBuffer.ToString(),
                    RawValue = textBuffer.ToString(),
                    Position = textStartPosition
                });
            }

            return tokens;
        }
    }
}
