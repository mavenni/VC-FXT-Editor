using Core.Diagnostics;
using Core.Models;
using Core.Reader;

namespace Editor
{
    public partial class MainForm : Form
    {
        private List<FxtDiagnostic> currentDiagnostics = new();
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DataGridViewTextBoxColumn fxtKey = new();
            DataGridViewTextBoxColumn fxtValue = new();

            fxtKey.Name = "FxtKey";
            fxtKey.HeaderText = "Name";
            fxtKey.MaxInputLength = 7;
            fxtKey.Width = 200;

            fxtValue.Name = "FxtValue";
            fxtValue.HeaderText = "Text";
            fxtValue.ReadOnly = true;
            fxtValue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvFxt.Columns.AddRange(fxtKey, fxtValue);

            SetStatus("Ready");

            UpdateDiagnosticsStatus();
        }

        private void SetStatus(string status)
        {
            lblEditorStatus.Text = status;
        }

        private void UpdateDiagnosticsStatus()
        {
            int warnings = currentDiagnostics.Count(d => d.Severity == FxtDiagnosticSeverity.Warning);
            int errors = currentDiagnostics.Count(d => d.Severity == FxtDiagnosticSeverity.Error);
            int info = currentDiagnostics.Count(d => d.Severity == FxtDiagnosticSeverity.Info);

            lblDiagnosticsStatus.Text = $"{warnings} Warnings, {errors} Errors, {info} Info";
        }

        private void ClearFxts()
        {
            dgvFxt.Rows.Clear();
        }

        private void ClearDiagnostics()
        {
            currentDiagnostics.Clear();

            lblDiagnosticsStatus.Text = $"0 Warnings, 0 Errors, 0 Info";
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearDiagnostics();
            ClearFxts();

            Text = "Untitled - VC FXT Editor";

            SetStatus("New file created.");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ofdFxt.ShowDialog() == DialogResult.OK)
            {
                string fxtFilePath = ofdFxt.FileName;
                string fxtFileName = ofdFxt.SafeFileName;
                string fxtText = File.ReadAllText(fxtFilePath);

                FxtReader fxtReader = new();
                FxtReadResult fxtResult = fxtReader.Read(fxtText);

                ClearFxts();
                ClearDiagnostics();

                foreach (FxtEntry entry in fxtResult.Entries)
                {
                    dgvFxt.Rows.Add(entry.Key, entry.Value);
                }

                currentDiagnostics.AddRange(fxtResult.Diagnostics);

                UpdateDiagnosticsStatus();

                Text = $"{fxtFileName} - VC FXT Editor";

                SetStatus($"'{fxtFileName}' is loaded.");
            }
        }

        private void lblDiagnosticsStatus_Click(object sender, EventArgs e)
        {
            using (DiagnosticsForm diagnostcis = new(currentDiagnostics))
            {
                diagnostcis.ShowDialog(this);
            }
        }

        private void dgvFxt_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvFxt.Columns[e.ColumnIndex].Name == "FxtKey")
            {
                string fxtKey = (e.FormattedValue?.ToString() ?? "").Trim().ToUpperInvariant();

                if (fxtKey.Contains(' '))
                {
                    dgvFxt.Rows[e.RowIndex].ErrorText = "Wrong usage! (Ex: MY_TEXT)";

                    SetStatus("Wrong usage! (Ex: MY_TEXT)");

                    e.Cancel = true;
                    return;
                }
            }
        }

        private void dgvFxt_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvFxt.Columns[e.ColumnIndex].Name == "FxtValue")
            {
                DataGridViewRow row = dgvFxt.Rows[e.RowIndex];

                string fxtKey = row.Cells["FxtKey"].Value?.ToString() ?? "";
                string fxtValue = row.Cells["FxtValue"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(fxtKey))
                {
                    SetStatus("Please enter an FXT key.");

                    dgvFxt.CurrentCell = row.Cells["FxtKey"];
                    dgvFxt.BeginEdit(true);

                    return;
                }

                using (TextEditorForm editor = new(fxtKey, fxtValue))
                {
                    if (editor.ShowDialog(this) == DialogResult.OK)
                    {
                        row.Cells["FxtValue"].Value = editor.FxtValue;

                        SetStatus($"'{fxtKey}' updated.");
                    }
                }
            }
        }

        private void dgvFxt_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvFxt.Rows[e.RowIndex].ErrorText = string.Empty;

            SetStatus("Ready");
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            using (About about = new())
            {
                about.ShowDialog(this);
            }
        }
    }
}