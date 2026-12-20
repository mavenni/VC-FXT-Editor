using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VC_FXT_Editor.Core;

namespace VC_FXT_Editor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private List<FxtDiagnostic> diagnostics = new List<FxtDiagnostic>();
        private void Form1_Load(object sender, EventArgs e)
        {
            DataGridViewTextBoxColumn fxtKey = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn fxtName = new DataGridViewTextBoxColumn();

            fxtKey.Name = "FxtKey";
            fxtKey.HeaderText = "Name";
            fxtKey.MaxInputLength = 7;

            fxtName.Name = "FxtValue";
            fxtName.HeaderText = "Text";
            fxtName.ReadOnly = true;

            fxtView.Columns.Add(fxtKey);
            fxtView.Columns.Add(fxtName);

            diagnosticsStatusText.Enabled = false;
        }

        private void fxtView_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (fxtView.Columns[e.ColumnIndex].Name == "FxtKey")
            {
                string fxtKey = e.FormattedValue?.ToString().Trim().ToUpperInvariant();

                if (fxtKey.Contains(" "))
                {
                    fxtView.Rows[e.RowIndex].ErrorText = "Yanlış kullanım! (Örn: MY_TEXT)";
                    toolStripStatusLabel1.Text = "Sorun: FXT anahtarlarında boşluk kullanılamaz.";
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void fxtView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            fxtView.Rows[e.RowIndex].ErrorText = string.Empty;

            toolStripStatusLabel1.Text = "Hazır";
            toolStripStatusLabel1.ForeColor = SystemColors.ControlText;
        }

        private void fxtView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (fxtView.Columns[e.ColumnIndex].Name == "FxtValue")
            {
                DataGridViewRow row = fxtView.Rows[e.RowIndex];

                string fxtKey = row.Cells["FxtKey"].Value?.ToString() ?? "";
                string fxtValue = row.Cells["FxtValue"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(fxtKey))
                {
                    toolStripStatusLabel1.Text = "Uyarı: metni düzenlemek için önce FXT anahtarı girilmeli.";

                    fxtView.CurrentCell = row.Cells["FxtKey"];
                    fxtView.BeginEdit(true);

                    return;
                }

                using (TextEditorForm editor = new TextEditorForm(fxtKey, fxtValue))
                {
                    if(editor.ShowDialog() == DialogResult.OK)
                    {
                        if (row.IsNewRow)
                        {
                            fxtView.NotifyCurrentCellDirty(true);
                        }

                        row.Cells["FxtValue"].Value = editor.FxtValue;
                        toolStripStatusLabel1.Text = $"'{fxtKey}' güncellendi.";
                    }
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string FXT = File.ReadAllText(openFileDialog1.FileName, Encoding.ASCII);
                string fileName = openFileDialog1.SafeFileName;
                FxtParser fxt = new FxtParser();

                FxtParseResult result = fxt.Parse(FXT);

                fxtView.Rows.Clear();
                diagnostics.Clear();

                foreach (FxtEntry entry in result.Entries)
                {
                    
                    fxtView.Rows.Add(entry.Key, entry.Value);
                }

                List<string> messages = new List<string>();

                foreach (FxtDiagnostic diagnostic in result.Diagnostics)
                {
                    string status = "";

                    if (diagnostic.Severity == FxtDiagnosticSeverity.Error)
                        status = "Error";
                    else if (diagnostic.Severity == FxtDiagnosticSeverity.Warning)
                        status = "Warning";
                    else
                        status = "Unknown";


                    messages.Add($"{status}: {diagnostic.Message} (Line {diagnostic.Line})");
                }

                diagnostics.AddRange(result.Diagnostics);

                int warnings = result.Diagnostics.Count(
    d => d.Severity == FxtDiagnosticSeverity.Warning);

                int errors = result.Diagnostics.Count(
                    d => d.Severity == FxtDiagnosticSeverity.Error);

                int infos = result.Diagnostics.Count(
                    d => d.Severity == FxtDiagnosticSeverity.Info);

                diagnosticsStatusText.Text = $"{warnings} Warnings, {errors} Errors, {infos} Informations";
                diagnosticsStatusText.Enabled = true;

                Text = $"VC FXT Editor - {fileName}";
                toolStripStatusLabel1.Text = $"'{fileName}' is loaded.";
            }
        }

        private void diagnosticsStatusText_Click(object sender, EventArgs e)
        {
            using(DiagnosticsForm viewer = new DiagnosticsForm(diagnostics))
            {
                viewer.ShowDialog();
            }
        }
    }
}