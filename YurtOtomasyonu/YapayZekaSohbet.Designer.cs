namespace YurtOtomasyonu
{
    partial class YapayZekaSohbet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtSohbet = new DevExpress.XtraEditors.MemoEdit();
            this.txtSoru = new DevExpress.XtraEditors.TextEdit();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtSohbet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSohbet
            // 
            this.txtSohbet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSohbet.Location = new System.Drawing.Point(12, 12);
            this.txtSohbet.Name = "txtSohbet";
            this.txtSohbet.Properties.Appearance.Font = new System.Drawing.Font("Bahnschrift", 12F);
            this.txtSohbet.Properties.Appearance.Options.UseFont = true;
            this.txtSohbet.Properties.ReadOnly = true;
            this.txtSohbet.Size = new System.Drawing.Size(876, 420);
            this.txtSohbet.TabIndex = 2;
            // 
            // txtSoru
            // 
            this.txtSoru.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoru.Location = new System.Drawing.Point(12, 446);
            this.txtSoru.Name = "txtSoru";
            this.txtSoru.Properties.Appearance.Font = new System.Drawing.Font("Bahnschrift", 12F);
            this.txtSoru.Properties.Appearance.Options.UseFont = true;
            this.txtSoru.Properties.MaxLength = 500;
            this.txtSoru.Size = new System.Drawing.Size(740, 30);
            this.txtSoru.TabIndex = 0;
            // 
            // btnGonder
            // 
            this.btnGonder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGonder.Appearance.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Appearance.Options.UseFont = true;
            this.btnGonder.Location = new System.Drawing.Point(764, 443);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(124, 36);
            this.btnGonder.TabIndex = 1;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // YapayZekaSohbet
            // 
            this.AcceptButton = this.btnGonder;
            this.ClientSize = new System.Drawing.Size(900, 492);
            this.Controls.Add(this.txtSoru);
            this.Controls.Add(this.btnGonder);
            this.Controls.Add(this.txtSohbet);
            this.Name = "YapayZekaSohbet";
            this.Text = "Yapay Zeka Asistanı";
            ((System.ComponentModel.ISupportInitialize)(this.txtSohbet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.MemoEdit txtSohbet;
        private DevExpress.XtraEditors.TextEdit txtSoru;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
    }
}
