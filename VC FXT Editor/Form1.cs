using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

        private List<FxtDiagnostic> currentDiagnostics = new List<FxtDiagnostic>();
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

            SetStatus("Ready");
        }

        private void fxtView_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (fxtView.Columns[e.ColumnIndex].Name == "FxtKey")
            {
                string fxtKey = e.FormattedValue?.ToString().Trim().ToUpperInvariant();

                if (fxtKey.Contains(" "))
                {
                    fxtView.Rows[e.RowIndex].ErrorText = "Yanlış kullanım! (Örn: MY_TEXT)";
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void fxtView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            fxtView.Rows[e.RowIndex].ErrorText = string.Empty;

            SetStatus("Ready");
        }

        private void fxtView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (fxtView.Columns[e.ColumnIndex].Name == "FxtValue")
            {
                DataGridViewRow row = fxtView.Rows[e.RowIndex];

                string fxtKey = row.Cells["FxtKey"].Value?.ToString() ?? "";
                string fxtValue = row.Cells["FxtValue"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(fxtKey))
                {
                    SetStatus("FXT key is required.");

                    fxtView.CurrentCell = row.Cells["FxtKey"];
                    fxtView.BeginEdit(true);

                    return;
                }

                using (TextEditorForm editor = new TextEditorForm(fxtKey, fxtValue))
                {
                    if(editor.ShowDialog() == DialogResult.OK)
                    {
                        row.Cells["FxtValue"].Value = editor.FxtValue;

                        SetStatus($"'{fxtKey}' updated.");
                    }
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string FXT = File.ReadAllText(openFileDialog1.FileName); // Encoding sorunu üzerine düşünmeli.
                string fileName = openFileDialog1.SafeFileName;
                FxtReader fxt = new FxtReader();

                FxtReadResult result = fxt.Read(FXT);

                ClearFxtView();
                ClearDiagnostics();

                foreach (FxtEntry entry in result.Entries)
                {
                    
                    fxtView.Rows.Add(entry.Key, entry.Value);
                }

                currentDiagnostics.AddRange(result.Diagnostics);

                UpdateDiagnosticsStatus();

                Text = $"VC FXT Editor - {fileName}";

                SetStatus($"'{fileName}' is loaded.");
            }
        }

        private void diagnosticsStatusText_Click(object sender, EventArgs e)
        {
            using(DiagnosticsForm viewer = new DiagnosticsForm(currentDiagnostics))
            {
                viewer.ShowDialog(this);
            }
        }

        private void ClearDiagnostics()
        {
            currentDiagnostics.Clear();
            diagnosticsStatusText.Text = "";
        }

        private void ClearFxtView()
        {
            fxtView.Rows.Clear();
        }

        private void UpdateDiagnosticsStatus()
        {
            int warnings = currentDiagnostics.Count(
                d => d.Severity == FxtDiagnosticSeverity.Warning);
            int errors = currentDiagnostics.Count(
                d => d.Severity == FxtDiagnosticSeverity.Error);
            int infos = currentDiagnostics.Count(
                d => d.Severity == FxtDiagnosticSeverity.Info);

            diagnosticsStatusText.Text = $"{warnings} Warnings, {errors} Errors, {infos} Info";
            diagnosticsStatusText.Enabled = currentDiagnostics.Count > 0;
        }

        private void SetStatus(string message)
        {
            fxtEditorStatus.Text = message;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearDiagnostics();
            ClearFxtView();

            Text = "VC FXT Editor - Untitled";

            SetStatus("New file created.");
        }
    }
}