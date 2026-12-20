namespace VC_FXT_Editor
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
            this.editorTextBox = new System.Windows.Forms.TextBox();
            this.editorOkButton = new System.Windows.Forms.Button();
            this.editorCancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // editorTextBox
            // 
            this.editorTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.editorTextBox.Location = new System.Drawing.Point(0, 0);
            this.editorTextBox.Name = "editorTextBox";
            this.editorTextBox.Size = new System.Drawing.Size(732, 22);
            this.editorTextBox.TabIndex = 0;
            // 
            // editorOkButton
            // 
            this.editorOkButton.Location = new System.Drawing.Point(525, 110);
            this.editorOkButton.Name = "editorOkButton";
            this.editorOkButton.Size = new System.Drawing.Size(165, 39);
            this.editorOkButton.TabIndex = 1;
            this.editorOkButton.Text = "Tamam";
            this.editorOkButton.UseVisualStyleBackColor = true;
            this.editorOkButton.Click += new System.EventHandler(this.editorOkButton_Click);
            // 
            // editorCancelButton
            // 
            this.editorCancelButton.Location = new System.Drawing.Point(354, 110);
            this.editorCancelButton.Name = "editorCancelButton";
            this.editorCancelButton.Size = new System.Drawing.Size(165, 39);
            this.editorCancelButton.TabIndex = 2;
            this.editorCancelButton.Text = "İptal";
            this.editorCancelButton.UseVisualStyleBackColor = true;
            this.editorCancelButton.Click += new System.EventHandler(this.editorCancelButton_Click);
            // 
            // TextEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 453);
            this.Controls.Add(this.editorCancelButton);
            this.Controls.Add(this.editorOkButton);
            this.Controls.Add(this.editorTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "TextEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TextEditorForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TextEditorForm_FormClosing);
            this.Load += new System.EventHandler(this.TextEditorForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox editorTextBox;
        private System.Windows.Forms.Button editorOkButton;
        private System.Windows.Forms.Button editorCancelButton;
    }
}