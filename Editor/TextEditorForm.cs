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
    public partial class TextEditorForm : Form
    {
        public string? FxtValue { get; private set; }
        private readonly string _fxtValue;
        public TextEditorForm(string fxtKey, string fxtValue)
        {
            InitializeComponent();

            this.Text = $"Text Editor - {fxtKey}";
            this._fxtValue = fxtValue;
            this.txtFxtValue.Text = fxtValue;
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
