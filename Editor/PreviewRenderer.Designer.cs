namespace Editor
{
    partial class PreviewRenderer
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            rtbPreview = new RichTextBox();
            SuspendLayout();
            // 
            // rtbPreview
            // 
            rtbPreview.Dock = DockStyle.Fill;
            rtbPreview.Location = new Point(0, 0);
            rtbPreview.Name = "rtbPreview";
            rtbPreview.ReadOnly = true;
            rtbPreview.Size = new Size(533, 177);
            rtbPreview.TabIndex = 0;
            rtbPreview.Text = "";
            // 
            // PreviewRenderer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(rtbPreview);
            Name = "PreviewRenderer";
            Size = new Size(533, 177);
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtbPreview;
    }
}
