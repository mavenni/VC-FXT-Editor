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
            btnEditorCancel = new Button();
            previewRenderer1 = new PreviewRenderer();
            cbControlsList = new ComboBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            cbColorsList = new ComboBox();
            btnEditorBold = new Button();
            btnEditorFlash = new Button();
            btnEditorPlaceholder1 = new Button();
            btnEditorPlaceholder2 = new Button();
            flowLayoutPanel2 = new FlowLayoutPanel();
            btnEditorOK = new Button();
            btnEditorRevert = new Button();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // txtFxtValue
            // 
            txtFxtValue.Dock = DockStyle.Fill;
            txtFxtValue.Location = new Point(15, 15);
            txtFxtValue.Name = "txtFxtValue";
            txtFxtValue.Size = new Size(731, 27);
            txtFxtValue.TabIndex = 0;
            txtFxtValue.TextChanged += txtFxtValue_TextChanged;
            // 
            // btnEditorCancel
            // 
            btnEditorCancel.Location = new Point(504, 3);
            btnEditorCancel.Name = "btnEditorCancel";
            btnEditorCancel.Size = new Size(87, 29);
            btnEditorCancel.TabIndex = 2;
            btnEditorCancel.Text = "Cancel";
            btnEditorCancel.UseVisualStyleBackColor = true;
            btnEditorCancel.Click += btnEditorCancel_Click;
            // 
            // previewRenderer1
            // 
            previewRenderer1.Dock = DockStyle.Fill;
            previewRenderer1.Location = new Point(15, 124);
            previewRenderer1.Name = "previewRenderer1";
            previewRenderer1.Size = new Size(731, 50);
            previewRenderer1.TabIndex = 3;
            // 
            // cbControlsList
            // 
            cbControlsList.Anchor = AnchorStyles.None;
            cbControlsList.DropDownStyle = ComboBoxStyle.DropDownList;
            cbControlsList.FormattingEnabled = true;
            cbControlsList.IntegralHeight = false;
            cbControlsList.Location = new Point(80, 3);
            cbControlsList.MaxDropDownItems = 5;
            cbControlsList.Name = "cbControlsList";
            cbControlsList.Size = new Size(275, 28);
            cbControlsList.TabIndex = 0;
            cbControlsList.SelectionChangeCommitted += cbControlsList_SelectionChangeCommitted;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(txtFxtValue, 0, 0);
            tableLayoutPanel1.Controls.Add(previewRenderer1, 0, 2);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 1);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel2, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(12);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(761, 215);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(cbControlsList);
            flowLayoutPanel1.Controls.Add(label2);
            flowLayoutPanel1.Controls.Add(cbColorsList);
            flowLayoutPanel1.Controls.Add(btnEditorBold);
            flowLayoutPanel1.Controls.Add(btnEditorFlash);
            flowLayoutPanel1.Controls.Add(btnEditorPlaceholder1);
            flowLayoutPanel1.Controls.Add(btnEditorPlaceholder2);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(15, 48);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(731, 70);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(3, 7);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 1;
            label1.Text = "Insert key";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(361, 7);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 2;
            label2.Text = "Insert color";
            // 
            // cbColorsList
            // 
            cbColorsList.Anchor = AnchorStyles.None;
            cbColorsList.DropDownStyle = ComboBoxStyle.DropDownList;
            cbColorsList.FormattingEnabled = true;
            cbColorsList.IntegralHeight = false;
            cbColorsList.Location = new Point(450, 3);
            cbColorsList.MaxDropDownItems = 5;
            cbColorsList.Name = "cbColorsList";
            cbColorsList.Size = new Size(275, 28);
            cbColorsList.TabIndex = 3;
            cbColorsList.SelectionChangeCommitted += cbColorsList_SelectionChangeCommitted;
            // 
            // btnEditorBold
            // 
            btnEditorBold.AutoSize = true;
            btnEditorBold.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEditorBold.Location = new Point(3, 37);
            btnEditorBold.Name = "btnEditorBold";
            btnEditorBold.Size = new Size(71, 30);
            btnEditorBold.TabIndex = 4;
            btnEditorBold.Text = "B";
            btnEditorBold.UseVisualStyleBackColor = true;
            btnEditorBold.Click += btnEditorBold_Click;
            // 
            // btnEditorFlash
            // 
            btnEditorFlash.AutoSize = true;
            btnEditorFlash.Location = new Point(80, 37);
            btnEditorFlash.Name = "btnEditorFlash";
            btnEditorFlash.Size = new Size(83, 30);
            btnEditorFlash.TabIndex = 5;
            btnEditorFlash.Text = "Flash";
            btnEditorFlash.UseVisualStyleBackColor = true;
            btnEditorFlash.Click += btnEditorFlash_Click;
            // 
            // btnEditorPlaceholder1
            // 
            btnEditorPlaceholder1.AutoSize = true;
            btnEditorPlaceholder1.Location = new Point(169, 37);
            btnEditorPlaceholder1.Name = "btnEditorPlaceholder1";
            btnEditorPlaceholder1.Size = new Size(105, 30);
            btnEditorPlaceholder1.TabIndex = 6;
            btnEditorPlaceholder1.Text = "~1~ Number";
            btnEditorPlaceholder1.UseVisualStyleBackColor = true;
            btnEditorPlaceholder1.Click += btnEditorPlaceholder1_Click;
            // 
            // btnEditorPlaceholder2
            // 
            btnEditorPlaceholder2.AutoSize = true;
            btnEditorPlaceholder2.Location = new Point(280, 37);
            btnEditorPlaceholder2.Name = "btnEditorPlaceholder2";
            btnEditorPlaceholder2.Size = new Size(105, 30);
            btnEditorPlaceholder2.TabIndex = 7;
            btnEditorPlaceholder2.Text = "~a~ Text";
            btnEditorPlaceholder2.UseVisualStyleBackColor = true;
            btnEditorPlaceholder2.Click += btnEditorPlaceholder2_Click;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.Controls.Add(btnEditorOK);
            flowLayoutPanel2.Controls.Add(btnEditorCancel);
            flowLayoutPanel2.Controls.Add(btnEditorRevert);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel2.Location = new Point(15, 180);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(731, 35);
            flowLayoutPanel2.TabIndex = 2;
            // 
            // btnEditorOK
            // 
            btnEditorOK.Location = new Point(597, 3);
            btnEditorOK.Name = "btnEditorOK";
            btnEditorOK.Size = new Size(131, 29);
            btnEditorOK.TabIndex = 1;
            btnEditorOK.Text = "OK";
            btnEditorOK.UseVisualStyleBackColor = true;
            btnEditorOK.Click += btnEditorOK_Click;
            // 
            // btnEditorRevert
            // 
            btnEditorRevert.Location = new Point(398, 3);
            btnEditorRevert.Name = "btnEditorRevert";
            btnEditorRevert.Size = new Size(100, 29);
            btnEditorRevert.TabIndex = 3;
            btnEditorRevert.Text = "Revert";
            btnEditorRevert.UseVisualStyleBackColor = true;
            btnEditorRevert.Click += btnEditorRevert_Click;
            // 
            // TextEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(761, 215);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(779, 262);
            MinimizeBox = false;
            MinimumSize = new Size(779, 262);
            Name = "TextEditorForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Text Editor";
            FormClosing += TextEditorForm_FormClosing;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtFxtValue;
        private Button btnEditorCancel;
        private PreviewRenderer previewRenderer1;
        private ComboBox cbControlsList;
        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnEditorOK;
        private Label label1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label2;
        private ComboBox cbColorsList;
        private Button btnEditorRevert;
        private Button btnEditorBold;
        private Button btnEditorFlash;
        private Button btnEditorPlaceholder1;
        private Button btnEditorPlaceholder2;
    }
}