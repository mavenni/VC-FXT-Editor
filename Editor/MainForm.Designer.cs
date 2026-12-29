namespace Editor
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            msMain = new MenuStrip();
            tsmFile = new ToolStripMenuItem();
            tsmiNew = new ToolStripMenuItem();
            tsmiOpen = new ToolStripMenuItem();
            tsmiSave = new ToolStripMenuItem();
            tsmiExit = new ToolStripMenuItem();
            tsmView = new ToolStripMenuItem();
            tsmiShowComments = new ToolStripMenuItem();
            tsmHelp = new ToolStripMenuItem();
            tsmiAbout = new ToolStripMenuItem();
            dgvFxt = new DataGridView();
            cmsFxt = new ContextMenuStrip(components);
            tsmiInsertAbove = new ToolStripMenuItem();
            tsmiInsertBelow = new ToolStripMenuItem();
            ssMain = new StatusStrip();
            lblEditorStatus = new ToolStripStatusLabel();
            lblEditorSeparator = new ToolStripStatusLabel();
            lblDiagnosticsStatus = new ToolStripStatusLabel();
            ofdFxt = new OpenFileDialog();
            sfdFxt = new SaveFileDialog();
            tmrStatus = new System.Windows.Forms.Timer(components);
            msMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFxt).BeginInit();
            cmsFxt.SuspendLayout();
            ssMain.SuspendLayout();
            SuspendLayout();
            // 
            // msMain
            // 
            msMain.ImageScalingSize = new Size(20, 20);
            msMain.Items.AddRange(new ToolStripItem[] { tsmFile, tsmView, tsmHelp });
            msMain.Location = new Point(0, 0);
            msMain.Name = "msMain";
            msMain.Size = new Size(800, 28);
            msMain.TabIndex = 0;
            msMain.Text = "menuStrip1";
            // 
            // tsmFile
            // 
            tsmFile.DropDownItems.AddRange(new ToolStripItem[] { tsmiNew, tsmiOpen, tsmiSave, tsmiExit });
            tsmFile.Name = "tsmFile";
            tsmFile.Size = new Size(46, 24);
            tsmFile.Text = "File";
            // 
            // tsmiNew
            // 
            tsmiNew.Name = "tsmiNew";
            tsmiNew.Size = new Size(128, 26);
            tsmiNew.Text = "New";
            tsmiNew.Click += tsmiNew_Click;
            // 
            // tsmiOpen
            // 
            tsmiOpen.Name = "tsmiOpen";
            tsmiOpen.Size = new Size(128, 26);
            tsmiOpen.Text = "Open";
            tsmiOpen.Click += tsmiOpen_Click;
            // 
            // tsmiSave
            // 
            tsmiSave.Name = "tsmiSave";
            tsmiSave.Size = new Size(128, 26);
            tsmiSave.Text = "Save";
            tsmiSave.Click += tsmiSave_Click;
            // 
            // tsmiExit
            // 
            tsmiExit.Name = "tsmiExit";
            tsmiExit.Size = new Size(128, 26);
            tsmiExit.Text = "Exit";
            tsmiExit.Click += tsmiExit_Click;
            // 
            // tsmView
            // 
            tsmView.DropDownItems.AddRange(new ToolStripItem[] { tsmiShowComments });
            tsmView.Name = "tsmView";
            tsmView.Size = new Size(55, 24);
            tsmView.Text = "View";
            // 
            // tsmiShowComments
            // 
            tsmiShowComments.Checked = true;
            tsmiShowComments.CheckOnClick = true;
            tsmiShowComments.CheckState = CheckState.Checked;
            tsmiShowComments.Name = "tsmiShowComments";
            tsmiShowComments.Size = new Size(201, 26);
            tsmiShowComments.Text = "Show comments";
            tsmiShowComments.Click += tsmiShowComments_Click;
            // 
            // tsmHelp
            // 
            tsmHelp.DropDownItems.AddRange(new ToolStripItem[] { tsmiAbout });
            tsmHelp.Name = "tsmHelp";
            tsmHelp.Size = new Size(55, 24);
            tsmHelp.Text = "Help";
            // 
            // tsmiAbout
            // 
            tsmiAbout.Name = "tsmiAbout";
            tsmiAbout.Size = new Size(133, 26);
            tsmiAbout.Text = "About";
            tsmiAbout.Click += tsmiAbout_Click;
            // 
            // dgvFxt
            // 
            dgvFxt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFxt.ContextMenuStrip = cmsFxt;
            dgvFxt.Dock = DockStyle.Fill;
            dgvFxt.Location = new Point(0, 28);
            dgvFxt.Name = "dgvFxt";
            dgvFxt.RowHeadersWidth = 51;
            dgvFxt.Size = new Size(800, 422);
            dgvFxt.TabIndex = 1;
            dgvFxt.CellDoubleClick += dgvFxt_CellDoubleClick;
            dgvFxt.CellEndEdit += dgvFxt_CellEndEdit;
            dgvFxt.CellMouseDown += dgvFxt_CellMouseDown;
            dgvFxt.CellValidating += dgvFxt_CellValidating;
            dgvFxt.CellValueChanged += dgvFxt_CellValueChanged;
            dgvFxt.EditingControlShowing += dgvFxt_EditingControlShowing;
            dgvFxt.UserDeletedRow += dgvFxt_UserDeletedRow;
            // 
            // cmsFxt
            // 
            cmsFxt.ImageScalingSize = new Size(20, 20);
            cmsFxt.Items.AddRange(new ToolStripItem[] { tsmiInsertAbove, tsmiInsertBelow });
            cmsFxt.Name = "contextMenuStrip1";
            cmsFxt.Size = new Size(189, 52);
            // 
            // tsmiInsertAbove
            // 
            tsmiInsertAbove.Name = "tsmiInsertAbove";
            tsmiInsertAbove.Size = new Size(188, 24);
            tsmiInsertAbove.Text = "Insert row above";
            tsmiInsertAbove.Click += tsmiInsertAbove_Click;
            // 
            // tsmiInsertBelow
            // 
            tsmiInsertBelow.Name = "tsmiInsertBelow";
            tsmiInsertBelow.Size = new Size(188, 24);
            tsmiInsertBelow.Text = "Insert row below";
            tsmiInsertBelow.Click += tsmiInsertBelow_Click;
            // 
            // ssMain
            // 
            ssMain.ImageScalingSize = new Size(20, 20);
            ssMain.Items.AddRange(new ToolStripItem[] { lblEditorStatus, lblEditorSeparator, lblDiagnosticsStatus });
            ssMain.Location = new Point(0, 428);
            ssMain.Name = "ssMain";
            ssMain.Size = new Size(800, 22);
            ssMain.TabIndex = 2;
            ssMain.Text = "statusStrip1";
            // 
            // lblEditorStatus
            // 
            lblEditorStatus.ImageAlign = ContentAlignment.MiddleLeft;
            lblEditorStatus.Name = "lblEditorStatus";
            lblEditorStatus.Size = new Size(0, 16);
            // 
            // lblEditorSeparator
            // 
            lblEditorSeparator.Name = "lblEditorSeparator";
            lblEditorSeparator.Size = new Size(785, 16);
            lblEditorSeparator.Spring = true;
            // 
            // lblDiagnosticsStatus
            // 
            lblDiagnosticsStatus.Name = "lblDiagnosticsStatus";
            lblDiagnosticsStatus.Size = new Size(0, 16);
            lblDiagnosticsStatus.TextAlign = ContentAlignment.MiddleRight;
            lblDiagnosticsStatus.Click += lblDiagnosticsStatus_Click;
            // 
            // ofdFxt
            // 
            ofdFxt.DefaultExt = "fxt";
            ofdFxt.Filter = "Fake Text files|*.fxt";
            // 
            // sfdFxt
            // 
            sfdFxt.DefaultExt = "fxt";
            sfdFxt.Filter = "Fake Text files|*.fxt";
            // 
            // tmrStatus
            // 
            tmrStatus.Interval = 3000;
            tmrStatus.Tick += tmrStatus_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ssMain);
            Controls.Add(dgvFxt);
            Controls.Add(msMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = msMain;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VC FXT Editor";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            msMain.ResumeLayout(false);
            msMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFxt).EndInit();
            cmsFxt.ResumeLayout(false);
            ssMain.ResumeLayout(false);
            ssMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msMain;
        private ToolStripMenuItem tsmFile;
        private ToolStripMenuItem tsmiNew;
        private ToolStripMenuItem tsmiOpen;
        private ToolStripMenuItem tsmiSave;
        private ToolStripMenuItem tsmiExit;
        private DataGridView dgvFxt;
        private StatusStrip ssMain;
        private ToolStripStatusLabel lblEditorStatus;
        private ToolStripStatusLabel lblDiagnosticsStatus;
        private ToolStripStatusLabel lblEditorSeparator;
        private OpenFileDialog ofdFxt;
        private SaveFileDialog sfdFxt;
        private ToolStripMenuItem tsmHelp;
        private ToolStripMenuItem tsmiAbout;
        private ToolStripMenuItem tsmView;
        private ToolStripMenuItem tsmiShowComments;
        private System.Windows.Forms.Timer tmrStatus;
        private ContextMenuStrip cmsFxt;
        private ToolStripMenuItem tsmiInsertAbove;
        private ToolStripMenuItem tsmiInsertBelow;
    }
}
