using System;
using System.Windows.Forms;

namespace VC_FXT_Editor
{
    public partial class TextEditorForm : Form
    {
        public string FxtValue { get; private set; }
        private string _fxtValue;
        public TextEditorForm(string fxtkey, string fxtValue)
        {
            InitializeComponent();

            this.Text = $"Text Editor - {fxtkey}";
            this._fxtValue = fxtValue ;
            this.editorTextBox.Text = fxtValue;
        }

        private void TextEditorForm_Load(object sender, EventArgs e)
        {
            
        }

        private void editorOkButton_Click(object sender, EventArgs e)
        {
            FxtValue = editorTextBox.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void editorCancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void TextEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(this.DialogResult != DialogResult.OK && editorTextBox.Text != _fxtValue)
            {
                var answer = MessageBox.Show("Yaptığınız değişiklikler kaydedilmedi. Çıkmak istediğinize emin misiniz?",
                    "Kaydedilmemiş Değişiklikler", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}