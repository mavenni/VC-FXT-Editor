namespace Editor
{
    partial class TextEditorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextEditorForm));
            txtFxtValue = new TextBox();
            btnEditorOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // txtFxtValue
            // 
            txtFxtValue.Dock = DockStyle.Fill;
            txtFxtValue.Location = new Point(0, 0);
            txtFxtValue.Name = "txtFxtValue";
            txtFxtValue.Size = new Size(732, 27);
            txtFxtValue.TabIndex = 0;
            // 
            // btnEditorOK
            // 
            btnEditorOK.Location = new Point(589, 43);
            btnEditorOK.Name = "btnEditorOK";
            btnEditorOK.Size = new Size(131, 29);
            btnEditorOK.TabIndex = 1;
            btnEditorOK.Text = "Tamam";
            btnEditorOK.UseVisualStyleBackColor = true;
            btnEditorOK.Click += btnEditorOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(496, 43);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(87, 29);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "İptal";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // TextEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 78);
            Controls.Add(btnCancel);
            Controls.Add(btnEditorOK);
            Controls.Add(txtFxtValue);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TextEditorForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Text Editor";
            FormClosing += TextEditorForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFxtValue;
        private Button btnEditorOK;
        private Button btnCancel;
    }
}