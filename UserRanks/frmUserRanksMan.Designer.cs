namespace UserRanks
{
    partial class frmUserRanksMan
    {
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
            this.lblCodeRank = new System.Windows.Forms.Label();
            this.lblDescRank = new System.Windows.Forms.Label();
            this.txtCodeRank = new ProjecteSecureCoreS2AM.SWTextBox();
            this.txtDescRank = new ProjecteSecureCoreS2AM.SWTextBox();
            this.SuspendLayout();
            // 
            // lblCodeRank
            // 
            this.lblCodeRank.AutoSize = true;
            this.lblCodeRank.Location = new System.Drawing.Point(24, 72);
            this.lblCodeRank.Name = "lblCodeRank";
            this.lblCodeRank.Size = new System.Drawing.Size(36, 17);
            this.lblCodeRank.TabIndex = 0;
            this.lblCodeRank.Text = "Codi";
            // 
            // lblDescRank
            // 
            this.lblDescRank.AutoSize = true;
            this.lblDescRank.Location = new System.Drawing.Point(24, 110);
            this.lblDescRank.Name = "lblDescRank";
            this.lblDescRank.Size = new System.Drawing.Size(74, 17);
            this.lblDescRank.TabIndex = 2;
            this.lblDescRank.Text = "Descripció";
            // 
            // txtCodeRank
            // 
            this.txtCodeRank.CampoBD = "CodeRank";
            this.txtCodeRank.ColorFoco = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(76)))));
            this.txtCodeRank.EsClaveForanea = false;
            this.txtCodeRank.Location = new System.Drawing.Point(160, 69);
            this.txtCodeRank.MaxLength = 12;
            this.txtCodeRank.Name = "txtCodeRank";
            this.txtCodeRank.PuedeEstarVacio = false;
            this.txtCodeRank.Size = new System.Drawing.Size(150, 22);
            this.txtCodeRank.TabIndex = 1;
            this.txtCodeRank.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            // 
            // txtDescRank
            // 
            this.txtDescRank.CampoBD = "DescRank";
            this.txtDescRank.ColorFoco = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(76)))));
            this.txtDescRank.EsClaveForanea = false;
            this.txtDescRank.Location = new System.Drawing.Point(160, 107);
            this.txtDescRank.MaxLength = 50;
            this.txtDescRank.Name = "txtDescRank";
            this.txtDescRank.PuedeEstarVacio = false;
            this.txtDescRank.Size = new System.Drawing.Size(334, 22);
            this.txtDescRank.TabIndex = 3;
            this.txtDescRank.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            // 
            // frmUserRanksMan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.txtDescRank);
            this.Controls.Add(this.lblDescRank);
            this.Controls.Add(this.txtCodeRank);
            this.Controls.Add(this.lblCodeRank);
            this.Name = "frmUserRanksMan";
            this.Text = "UserRanks";
            this.Load += new System.EventHandler(this.frmUserRanksMan_Load);
            this.Controls.SetChildIndex(this.lblCodeRank, 0);
            this.Controls.SetChildIndex(this.txtCodeRank, 0);
            this.Controls.SetChildIndex(this.lblDescRank, 0);
            this.Controls.SetChildIndex(this.txtDescRank, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodeRank;
        private System.Windows.Forms.Label lblDescRank;
        private ProjecteSecureCoreS2AM.SWTextBox txtCodeRank;
        private ProjecteSecureCoreS2AM.SWTextBox txtDescRank;
    }
}
