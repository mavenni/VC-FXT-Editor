using Core;
using Core.Models;
using System.Text;

namespace Editor
{
    public partial class MainForm : Form
    {
        private List<FxtDiagnostic> currentDiagnostics = [];
        private readonly FxtProcessor processor = new();
        private bool IsModified { get; set; } = false;
        private string? currentFilePath;
        private string currentName = "Untitled";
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

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!IsModified) return;

            var result = MessageBox.Show(
                "You have unsaved changes. Do you want to save before exiting?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            if (result == DialogResult.Yes && !Save())
            {
                e.Cancel = true;
            }
        }

        private void tsmiNew_Click(object sender, EventArgs e)
        {
            if (IsModified)
            {
                var result = MessageBox.Show(
                "You have unsaved changes. Do you want to save before creating a new file?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel)
                {
                    return;
                }

                if (result == DialogResult.OK && !Save())
                {
                    return;
                }
            }

            ClearFxts();

            IsModified = false;
            currentFilePath = null;
            currentName = "Untitled";

            SetTitle(currentName);
            SetStatus("New file created.");
            RefreshDiagnostics();
        }

        private void tsmiOpen_Click(object sender, EventArgs e)
        {
            if (ofdFxt.ShowDialog() == DialogResult.OK)
            {
                string fxtFilePath = ofdFxt.FileName;
                string fxtFileName = ofdFxt.SafeFileName;
                string fxtText = File.ReadAllText(fxtFilePath, Encoding.Latin1);

                FxtReadResult fxtResult = processor.Process(fxtText);

                ClearFxts();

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


                SetTitle(fxtFileName);
                SetStatus($"'{fxtFileName}' is loaded.");

                currentFilePath = fxtFilePath;
                RefreshDiagnostics();
            }
        }

        private void tsmiSave_Click(object sender, EventArgs e) => Save();
        private void tsmiExit_Click(object sender, EventArgs e) => Close();

        private void tsmiShowComments_Click(object sender, EventArgs e) => ApplyCommentsFilter();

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

        private void tsmiInsertAbove_Click(object sender, EventArgs e) => InsertRow(0);
        private void tsmiInsertBelow_Click(object sender, EventArgs e) => InsertRow(1);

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
                        SetTitle(currentName);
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

            RefreshDiagnostics();
        }

        private void dgvFxt_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            IsModified = true;

            RefreshDiagnostics();
        }

        private void tmrStatus_Tick(object sender, EventArgs e)
        {
            tmrStatus.Stop();

            lblEditorStatus.Text = "Ready";
        }

        private void SetStatus(string status)
        {
            lblEditorStatus.Text = status;

            tmrStatus.Stop();
            if (status != "Ready") tmrStatus.Start();
        }

        private void SetTitle(string name)
        {
            currentName = name;
            Text = $"{name}{(IsModified ? "*" : "")} - VC FXT Editor";
        }
        private void RefreshDiagnostics()
        {
            currentDiagnostics = processor.Process(BuildContent()).Diagnostics;
            UpdateDiagnosticsStatus();
        }

        private void UpdateDiagnosticsStatus()
        {
            int warnings = currentDiagnostics.Count(d => d.Severity == FxtDiagnosticSeverity.Warning);
            int errors = currentDiagnostics.Count(d => d.Severity == FxtDiagnosticSeverity.Error);
            int info = currentDiagnostics.Count(d => d.Severity == FxtDiagnosticSeverity.Info);

            lblDiagnosticsStatus.Text = $"{warnings} Warnings, {errors} Errors, {info} Info";
        }

        private void ClearFxts() => dgvFxt.Rows.Clear();

        private void ApplyCommentsFilter()
        {
            dgvFxt.CurrentCell = null;

            foreach (DataGridViewRow row in dgvFxt.Rows)
            {
                if (row.Tag is FxtTriviaLine)
                    row.Visible = tsmiShowComments.Checked;
            }
        }

        private void InsertRow(int offset)
        {
            if (dgvFxt.CurrentRow is not { } current) return;

            int index = current.IsNewRow ? current.Index : current.Index + offset;

            dgvFxt.Rows.Insert(index, "", "");
            dgvFxt.CurrentCell = dgvFxt.Rows[index].Cells["FxtKey"];
            IsModified = true;
            RefreshDiagnostics();
            dgvFxt.BeginEdit(true);
        }

        private string BuildContent()
        {
            var lines = dgvFxt.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Where(r => r.Tag is FxtTriviaLine || !string.IsNullOrWhiteSpace(r.Cells["FxtKey"].Value?.ToString()))
                .Select(r => r.Tag is FxtTriviaLine t
                    ? t.Content
                    : $"{r.Cells["FxtKey"].Value} {r.Cells["FxtValue"].Value}".TrimEnd());

            return string.Join("\r\n", lines);
        }

        private bool Save()
        {
            if (!dgvFxt.EndEdit()) return false;

            string? path = currentFilePath;

            if (!IsModified && path != null)
            {
                SetStatus("No changes to save.");
                return true;
            }

            if (path == null)
            {
                if (sfdFxt.ShowDialog() != DialogResult.OK) return false;
                path = sfdFxt.FileName;
            }

            string temp = path + ".tmp";

            try
            {
                File.WriteAllText(temp, BuildContent(), Encoding.Latin1);
                File.Move(temp, path, true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
            finally
            {
                try
                {
                    if (File.Exists(temp))
                    {
                        File.Delete(temp);
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // // Ignore cleanup failures.
                }
            }

            currentFilePath = path;
            currentName = Path.GetFileName(currentFilePath);
            IsModified = false;
            SetTitle(currentName);
            SetStatus("Saved.");
            return true;
        }

        private void dgvFxt_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;
            if (!dgvFxt.EndEdit()) return;

            dgvFxt.CurrentCell = dgvFxt.Rows[e.RowIndex].Cells["FxtKey"];
        }
    }
}