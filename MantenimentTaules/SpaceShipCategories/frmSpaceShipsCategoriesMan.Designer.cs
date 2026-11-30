namespace SpaceShipCategories
{
    partial class frmSpaceShipsCategoriesMan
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
            this.lblCodi = new System.Windows.Forms.Label();
            this.txtCodi = new ProjecteSecureCoreS2AM.SWTextBox();
            this.lblDescripcio = new System.Windows.Forms.Label();
            this.txtDescripcio = new ProjecteSecureCoreS2AM.SWTextBox();
            this.SuspendLayout();
            //
            // lblCodi
            //
            this.lblCodi.AutoSize = true;
            this.lblCodi.Location = new System.Drawing.Point(24, 83);
            this.lblCodi.Name = "lblCodi";
            this.lblCodi.Size = new System.Drawing.Size(38, 16);
            this.lblCodi.TabIndex = 1;
            this.lblCodi.Text = "Codi:";
            //
            // txtCodi
            //
            this.txtCodi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.txtCodi.CampoBD = "CodeSpaceShipCategory";
            this.txtCodi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.txtCodi.Location = new System.Drawing.Point(140, 80);
            this.txtCodi.MaxLength = 12;
            this.txtCodi.Name = "txtCodi";
            this.txtCodi.PuedeEstarVacio = false;
            this.txtCodi.Size = new System.Drawing.Size(150, 22);
            this.txtCodi.TabIndex = 2;
            this.txtCodi.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // lblDescripcio
            //
            this.lblDescripcio.AutoSize = true;
            this.lblDescripcio.Location = new System.Drawing.Point(24, 123);
            this.lblDescripcio.Name = "lblDescripcio";
            this.lblDescripcio.Size = new System.Drawing.Size(78, 16);
            this.lblDescripcio.TabIndex = 3;
            this.lblDescripcio.Text = "Descripció:";
            //
            // txtDescripcio
            //
            this.txtDescripcio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.txtDescripcio.CampoBD = "DescSpaceShipCategory";
            this.txtDescripcio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.txtDescripcio.Location = new System.Drawing.Point(140, 120);
            this.txtDescripcio.MaxLength = 50;
            this.txtDescripcio.Name = "txtDescripcio";
            this.txtDescripcio.PuedeEstarVacio = true;
            this.txtDescripcio.Size = new System.Drawing.Size(350, 22);
            this.txtDescripcio.TabIndex = 4;
            this.txtDescripcio.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // frmSpaceShipsCategoriesMan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.txtDescripcio);
            this.Controls.Add(this.lblDescripcio);
            this.Controls.Add(this.txtCodi);
            this.Controls.Add(this.lblCodi);
            this.Name = "frmSpaceShipsCategoriesMan";
            this.Text = "SpaceShipCategories";
            this.Controls.SetChildIndex(this.lblCodi, 0);
            this.Controls.SetChildIndex(this.txtCodi, 0);
            this.Controls.SetChildIndex(this.lblDescripcio, 0);
            this.Controls.SetChildIndex(this.txtDescripcio, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodi;
        private ProjecteSecureCoreS2AM.SWTextBox txtCodi;
        private System.Windows.Forms.Label lblDescripcio;
        private ProjecteSecureCoreS2AM.SWTextBox txtDescripcio;
    }
}
