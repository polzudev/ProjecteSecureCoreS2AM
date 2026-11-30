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
            this.lblCodeCategory.Size = new System.Drawing.Size(39, 16);
            this.lblCodeCategory.TabIndex = 0;
            this.lblCodeCategory.Text = "Codi";
            //
            // txtCodeCategory
            //
            this.txtCodeCategory.CampoBD = "CodeCategory";
            this.txtCodeCategory.EsClaveForanea = false;
            this.txtCodeCategory.Location = new System.Drawing.Point(160, 69);
            this.txtCodeCategory.MaxLength = 12;
            this.txtCodeCategory.Name = "txtCodeCategory";
            this.txtCodeCategory.PuedeEstarVacio = false;
            this.txtCodeCategory.Size = new System.Drawing.Size(150, 22);
            this.txtCodeCategory.TabIndex = 1;
            this.txtCodeCategory.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // lblDescCategory
            //
            this.lblDescCategory.AutoSize = true;
            this.lblDescCategory.Location = new System.Drawing.Point(24, 110);
            this.lblDescCategory.Name = "lblDescCategory";
            this.lblDescCategory.Size = new System.Drawing.Size(76, 16);
            this.lblDescCategory.TabIndex = 2;
            this.lblDescCategory.Text = "Descripció";
            //
            // txtDescCategory
            //
            this.txtDescCategory.CampoBD = "DescCategory";
            this.txtDescCategory.EsClaveForanea = false;
            this.txtDescCategory.Location = new System.Drawing.Point(160, 107);
            this.txtDescCategory.MaxLength = 50;
            this.txtDescCategory.Name = "txtDescCategory";
            this.txtDescCategory.PuedeEstarVacio = false;
            this.txtDescCategory.Size = new System.Drawing.Size(334, 22);
            this.txtDescCategory.TabIndex = 3;
            this.txtDescCategory.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // lblAccessLevel
            //
            this.lblAccessLevel.AutoSize = true;
            this.lblAccessLevel.Location = new System.Drawing.Point(24, 148);
            this.lblAccessLevel.Name = "lblAccessLevel";
            this.lblAccessLevel.Size = new System.Drawing.Size(103, 16);
            this.lblAccessLevel.TabIndex = 4;
            this.lblAccessLevel.Text = "Nivell d'accés";
            //
            // txtAccessLevel
            //
            this.txtAccessLevel.CampoBD = "AccessLevel";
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
