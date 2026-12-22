namespace Editor
{
    partial class DiagnosticsForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiagnosticsForm));
            lvwDiagnostics = new ListView();
            imgDiagnostics = new ImageList(components);
            SuspendLayout();
            // 
            // lvwDiagnostics
            // 
            lvwDiagnostics.Dock = DockStyle.Fill;
            lvwDiagnostics.FullRowSelect = true;
            lvwDiagnostics.GridLines = true;
            lvwDiagnostics.Location = new Point(0, 0);
            lvwDiagnostics.Name = "lvwDiagnostics";
            lvwDiagnostics.Size = new Size(800, 450);
            lvwDiagnostics.SmallImageList = imgDiagnostics;
            lvwDiagnostics.TabIndex = 0;
            lvwDiagnostics.UseCompatibleStateImageBehavior = false;
            lvwDiagnostics.View = View.Details;
            // 
            // imgDiagnostics
            // 
            imgDiagnostics.ColorDepth = ColorDepth.Depth32Bit;
            imgDiagnostics.ImageStream = (ImageListStreamer)resources.GetObject("imgDiagnostics.ImageStream");
            imgDiagnostics.TransparentColor = Color.Transparent;
            imgDiagnostics.Images.SetKeyName(0, "info");
            imgDiagnostics.Images.SetKeyName(1, "error");
            imgDiagnostics.Images.SetKeyName(2, "warning");
            // 
            // DiagnosticsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lvwDiagnostics);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DiagnosticsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Diagnostics";
            ResumeLayout(false);
        }

        #endregion

        private ListView lvwDiagnostics;
        private ImageList imgDiagnostics;
    }
}