using Core;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Editor
{
    public partial class TextEditorForm : Form
    {
        public string? FxtValue { get; private set; }
        private readonly string _fxtValue;
        private readonly FxtProcessor _processor = new();
        public TextEditorForm(string fxtKey, string fxtValue)
        {
            InitializeComponent();

            this.Text = $"Text Editor - {fxtKey}";
            this._fxtValue = fxtValue;
            this.txtFxtValue.Text = fxtValue;

            this.cbControlsList.Items.Insert(0,"Select a control code...");
            this.cbControlsList.DataSource = FxtTokenDefinitions.ControlCodes;
            this.cbColorsList.DataSource = FxtTokenDefinitions.Colors;
            this.cbControlsList.IntegralHeight = false;
            this.cbControlsList.DropDownHeight = cbControlsList.ItemHeight * 5;
            this.cbColorsList.SelectedIndex = -1;
            this.cbControlsList.SelectedIndex = -1;
        }

        private void TextEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK && txtFxtValue.Text != _fxtValue)
            {
                var answer = MessageBox.Show("Yaptığınız değişiklikler kaydedilmedi. Çıkmak istediğinize emin misiniz?",
                    "Kaydedilmemiş Değişiklikler", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btnEditorOK_Click(object sender, EventArgs e)
        {
            FxtValue = txtFxtValue.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnEditorCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtFxtValue_TextChanged(object sender, EventArgs e)
        {
            List<FxtTextSegment> segments = _processor.ProcessValue(txtFxtValue.Text);

            previewRenderer1.Render(segments);
        }

        private void cbColorsList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            FxtColor color = (FxtColor)cbColorsList.SelectedItem;
            txtFxtValue.SelectedText = $"~{color.Code}~";
            txtFxtValue.Focus();
        }

        private void btnEditorRevert_Click(object sender, EventArgs e)
        {
            txtFxtValue.Text = _fxtValue;
            txtFxtValue.SelectionStart = 0;
            this.FxtValue = _fxtValue;
        }

        private void cbControlsList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string item = cbControlsList.SelectedItem?.ToString() ?? "";
            if (item.Length == 0) return;

            txtFxtValue.SelectedText = $"~k~~{item}~";
            txtFxtValue.Focus();
        }

        private void btnEditorBold_Click(object sender, EventArgs e)
        {
            string text = txtFxtValue.SelectedText;

            if (!string.IsNullOrEmpty(text))
            {
                txtFxtValue.SelectedText = $"~B~{text}~B~";
            } else
            {
                txtFxtValue.SelectedText = $"~B~";
            }

                txtFxtValue.Focus();
        }

        private void btnEditorFlash_Click(object sender, EventArgs e)
        {
            string text = txtFxtValue.SelectedText;

            if (!string.IsNullOrEmpty(text))
            {
                txtFxtValue.SelectedText = $"~f~{text}~f~";
            }
            else
            {
                txtFxtValue.SelectedText = $"~f~";
            }

            txtFxtValue.Focus();
        }

        private void btnEditorPlaceholder1_Click(object sender, EventArgs e)
        {
            txtFxtValue.SelectedText = $"~1~";
        }

        private void btnEditorPlaceholder2_Click(object sender, EventArgs e)
        {
            txtFxtValue.SelectedText = $"~a~";
        }
    }
}