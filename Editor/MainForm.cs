using Core;
using Core.Models;
using System.Text;

namespace Editor
{
    public partial class MainForm : Form
    {
        private List<FxtDiagnostic> currentDiagnostics = new();
        private bool IsModified { get; set; } = false;
        private string? currentFilePath;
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

        private void tsmiNew_Click(object sender, EventArgs e)
        {
            ClearDiagnostics();
            ClearFxts();

            Text = "Untitled - VC FXT Editor";

            SetStatus("New file created.");

            IsModified = false;
            currentFilePath = null;
        }

        private void tsmiOpen_Click(object sender, EventArgs e)
        {
            if (ofdFxt.ShowDialog() == DialogResult.OK)
            {
                string fxtFilePath = ofdFxt.FileName;
                string fxtFileName = ofdFxt.SafeFileName;
                string fxtText = File.ReadAllText(fxtFilePath, Encoding.Latin1);

                FxtProcessor fxtProcessor = new();
                FxtReadResult fxtResult = fxtProcessor.Process(fxtText);

                ClearFxts();
                ClearDiagnostics();

                foreach (FxtLine line in fxtResult.Lines)
                {
                    int i = line is FxtEntry entry
                        ? dgvFxt.Rows.Add(entry.Key, entry.Value)
                        : dgvFxt.Rows.Add("", ((FxtTriviaLine)line).Content);

                    DataGridViewRow row = dgvFxt.Rows[i];
                    row.Tag = line;

                    if (line is FxtTriviaLine)
                    {
                        row.ReadOnly = true;
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        row.Visible = tsmiShowComments.Checked;
                    }
                }

                IsModified = false;

                currentDiagnostics.AddRange(fxtResult.Diagnostics);

                UpdateDiagnosticsStatus();

                Text = $"{fxtFileName} - VC FXT Editor";

                SetStatus($"'{fxtFileName}' is loaded.");

                currentFilePath = fxtFilePath;
            }
        }

        private void tsmiSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tsmiShowComments_Click(object sender, EventArgs e)
        {
            ApplyCommentsFilter();
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            using (About about = new())
            {
                about.ShowDialog(this);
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
                string fxtKey = e.FormattedValue?.ToString() ?? "";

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
            if (dgvFxt.Rows[e.RowIndex].Tag is FxtTriviaLine) return;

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
                    if (editor.ShowDialog(this) == DialogResult.OK && editor.FxtValue != fxtValue)
                    {
                        row.Cells["FxtValue"].Value = editor.FxtValue;
                        IsModified = true;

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

        private void dgvFxt_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox box)
            {
                box.CharacterCasing = dgvFxt.CurrentCell?.OwningColumn.Name == "FxtKey"
                    ? CharacterCasing.Upper
                    : CharacterCasing.Normal;
            }
        }

        private void dgvFxt_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) IsModified = true;
        }

        private void dgvFxt_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            IsModified = true;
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

        private void ApplyCommentsFilter()
        {
            dgvFxt.CurrentCell = null;

            foreach (DataGridViewRow row in dgvFxt.Rows)
            {
                if (row.Tag is FxtTriviaLine)
                    row.Visible = tsmiShowComments.Checked;
            }
        }

        private bool Save()
        {
            if (!dgvFxt.EndEdit()) return false;

            string? path = currentFilePath;

            if(path == null)
            {
                if (sfdFxt.ShowDialog() != DialogResult.OK) return false;
                path = sfdFxt.FileName;
            }

            var lines = dgvFxt.Rows.Cast<DataGridViewRow>()
        .Where(r => !r.IsNewRow)
        .Where(r => r.Tag is FxtTriviaLine || !string.IsNullOrWhiteSpace(r.Cells["FxtKey"].Value?.ToString()))
        .Select(r => r.Tag is FxtTriviaLine t
            ? t.Content
            : $"{r.Cells["FxtKey"].Value} {r.Cells["FxtValue"].Value}".TrimEnd());

            try
            {
                string temp = path + ".tmp";
                File.WriteAllText(temp, string.Join("\r\n", lines), Encoding.Latin1);
                File.Move(temp, path, true);
            } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            currentFilePath = path;
            IsModified = false;
            Text = $"{Path.GetFileName(path)} - VC FXT Editor";
            SetStatus("Saved.");
            return true;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!IsModified) return;

            var result = MessageBox.Show(
                "You have unsaved changes. Do you want to save before exiting?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

            if(result == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
    }
}