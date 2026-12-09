namespace UserCategories
{
    partial class frmUserCategoriesMan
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
            this.lblCodeCategory = new System.Windows.Forms.Label();
            this.lblDescCategory = new System.Windows.Forms.Label();
            this.lblAccessLevel = new System.Windows.Forms.Label();
            this.txtCodeCategory = new ProjecteSecureCoreS2AM.SWTextBox();
            this.txtDescCategory = new ProjecteSecureCoreS2AM.SWTextBox();
            this.txtAccessLevel = new ProjecteSecureCoreS2AM.SWTextBox();
            this.SuspendLayout();
            // 
            // lblCodeCategory
            // 
            this.lblCodeCategory.AutoSize = true;
            this.lblCodeCategory.Location = new System.Drawing.Point(24, 72);
            this.lblCodeCategory.Name = "lblCodeCategory";
            this.lblCodeCategory.Size = new System.Drawing.Size(36, 17);
            this.lblCodeCategory.TabIndex = 0;
            this.lblCodeCategory.Text = "Codi";
            // 
            // lblDescCategory
            // 
            this.lblDescCategory.AutoSize = true;
            this.lblDescCategory.Location = new System.Drawing.Point(24, 110);
            this.lblDescCategory.Name = "lblDescCategory";
            this.lblDescCategory.Size = new System.Drawing.Size(74, 17);
            this.lblDescCategory.TabIndex = 2;
            this.lblDescCategory.Text = "Descripció";
            // 
            // lblAccessLevel
            // 
            this.lblAccessLevel.AutoSize = true;
            this.lblAccessLevel.Location = new System.Drawing.Point(24, 148);
            this.lblAccessLevel.Name = "lblAccessLevel";
            this.lblAccessLevel.Size = new System.Drawing.Size(94, 17);
            this.lblAccessLevel.TabIndex = 4;
            this.lblAccessLevel.Text = "Nivell d\'accés";
            // 
            // txtCodeCategory
            // 
            this.txtCodeCategory.CampoBD = "CodeCategory";
            this.txtCodeCategory.ColorFoco = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(76)))));
            this.txtCodeCategory.EsClaveForanea = false;
            this.txtCodeCategory.Location = new System.Drawing.Point(160, 69);
            this.txtCodeCategory.MaxLength = 12;
            this.txtCodeCategory.Name = "txtCodeCategory";
            this.txtCodeCategory.PuedeEstarVacio = false;
            this.txtCodeCategory.Size = new System.Drawing.Size(150, 22);
            this.txtCodeCategory.TabIndex = 1;
            this.txtCodeCategory.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            // 
            // txtDescCategory
            // 
            this.txtDescCategory.CampoBD = "DescCategory";
            this.txtDescCategory.ColorFoco = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(76)))));
            this.txtDescCategory.EsClaveForanea = false;
            this.txtDescCategory.Location = new System.Drawing.Point(160, 107);
            this.txtDescCategory.MaxLength = 50;
            this.txtDescCategory.Name = "txtDescCategory";
            this.txtDescCategory.PuedeEstarVacio = false;
            this.txtDescCategory.Size = new System.Drawing.Size(334, 22);
            this.txtDescCategory.TabIndex = 3;
            this.txtDescCategory.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            // 
            // txtAccessLevel
            // 
            this.txtAccessLevel.CampoBD = "AccessLevel";
            this.txtAccessLevel.ColorFoco = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(76)))));
            this.txtAccessLevel.EsClaveForanea = false;
            this.txtAccessLevel.Location = new System.Drawing.Point(160, 145);
            this.txtAccessLevel.Name = "txtAccessLevel";
            this.txtAccessLevel.PuedeEstarVacio = false;
            this.txtAccessLevel.Size = new System.Drawing.Size(80, 22);
            this.txtAccessLevel.TabIndex = 5;
            this.txtAccessLevel.Tipo = ProjecteSecureCoreS2AM.TipoDato.Numero;
            // 
            // frmUserCategoriesMan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.txtAccessLevel);
            this.Controls.Add(this.lblAccessLevel);
            this.Controls.Add(this.txtDescCategory);
            this.Controls.Add(this.lblDescCategory);
            this.Controls.Add(this.txtCodeCategory);
            this.Controls.Add(this.lblCodeCategory);
            this.Name = "frmUserCategoriesMan";
            this.Text = "UserCategories";
            this.Load += new System.EventHandler(this.frmUserCategoriesMan_Load);
            this.Controls.SetChildIndex(this.lblCodeCategory, 0);
            this.Controls.SetChildIndex(this.txtCodeCategory, 0);
            this.Controls.SetChildIndex(this.lblDescCategory, 0);
            this.Controls.SetChildIndex(this.txtDescCategory, 0);
            this.Controls.SetChildIndex(this.lblAccessLevel, 0);
            this.Controls.SetChildIndex(this.txtAccessLevel, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodeCategory;
        private System.Windows.Forms.Label lblDescCategory;
        private System.Windows.Forms.Label lblAccessLevel;
        private ProjecteSecureCoreS2AM.SWTextBox txtCodeCategory;
        private ProjecteSecureCoreS2AM.SWTextBox txtDescCategory;
        private ProjecteSecureCoreS2AM.SWTextBox txtAccessLevel;
    }
}
