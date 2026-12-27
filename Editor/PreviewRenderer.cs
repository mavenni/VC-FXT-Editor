using Core.Interpreter;
using Core.Lexer;
using Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Editor
{
    public partial class PreviewRenderer : UserControl
    {
        private readonly Dictionary<FontStyle, Font> _fonts = [];
        public PreviewRenderer()
        {
            InitializeComponent();

            rtbPreview.BackColor = Color.FromArgb(35, 35, 35);
            rtbPreview.Font = GetFont(FontStyle.Regular);
            rtbPreview.ForeColor = Color.White;
        }

        private Font GetFont(FontStyle style)
        {
            if (!_fonts.TryGetValue(style, out var font))
            {
                bool bold = style.HasFlag(FontStyle.Bold);
                string name = bold ? "Vice City Sans Bold" : "Vice City Sans Light";

                font = new Font(name, 9f, style);

                if(font.Name != name)
                {
                    font.Dispose();
                    font = new Font("Candara", 9f, style);
                }

                _fonts[style] = font;
            }

            return font;
        }

        public void Render(List<FxtTextSegment> segments)
        {
            rtbPreview.Clear();

            foreach (FxtTextSegment segment in segments)
            {
                rtbPreview.SelectionStart = rtbPreview.TextLength;
                rtbPreview.SelectionLength = 0;

                FxtColor? color = FxtTokenDefinitions.Colors.FirstOrDefault(c => c.Code == segment.Color);
                rtbPreview.SelectionColor = segment.Color == "default" ? Color.White : 
                    color?.Rgba ?? Color.DarkGray;
                FontStyle fontStyle = FontStyle.Regular;

                if (segment.IsBold)
                    fontStyle |= FontStyle.Bold;

                if (segment.Type == FxtSegmentType.Control ||
                    segment.Type == FxtSegmentType.StringPlaceholder ||
                    segment.Type == FxtSegmentType.NumberPlaceholder)
                    fontStyle |= FontStyle.Underline;

                rtbPreview.SelectionFont = GetFont(fontStyle);

                if(segment.Type == FxtSegmentType.LineBreak)
                    rtbPreview.SelectionColor = Color.DimGray;

                rtbPreview.AppendText(segment.Type switch
                {
                    FxtSegmentType.Control => $"[{segment.Text}]",
                    FxtSegmentType.NumberPlaceholder => "[number]",
                    FxtSegmentType.StringPlaceholder => "[string]",
                    FxtSegmentType.LineBreak => $"[{segment.Text}]",
                    _ => segment.Text
                });
            }

            rtbPreview.SelectionStart = 0;
            rtbPreview.SelectionLength = 0;
        }
    }
}