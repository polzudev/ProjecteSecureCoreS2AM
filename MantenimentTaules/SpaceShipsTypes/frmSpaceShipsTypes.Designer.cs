namespace SpaceShipsTypes
{
    partial class frmSpaceShipsTypes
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
            this.lblFiliacio = new System.Windows.Forms.Label();
            this.cmbFiliacio = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            //
            // lblCodi
            //
            this.lblCodi.AutoSize = true;
            this.lblCodi.Location = new System.Drawing.Point(24, 69);
            this.lblCodi.Name = "lblCodi";
            this.lblCodi.Size = new System.Drawing.Size(38, 16);
            this.lblCodi.TabIndex = 1;
            this.lblCodi.Text = "Codi:";
            //
            // txtCodi
            //
            this.txtCodi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.txtCodi.CampoBD = "CodeSpaceShipType";
            this.txtCodi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.txtCodi.Location = new System.Drawing.Point(140, 66);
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
            this.lblDescripcio.Location = new System.Drawing.Point(24, 99);
            this.lblDescripcio.Name = "lblDescripcio";
            this.lblDescripcio.Size = new System.Drawing.Size(78, 16);
            this.lblDescripcio.TabIndex = 3;
            this.lblDescripcio.Text = "Descripció:";
            //
            // txtDescripcio
            //
            this.txtDescripcio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.txtDescripcio.CampoBD = "DescSpaceShipType";
            this.txtDescripcio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.txtDescripcio.Location = new System.Drawing.Point(140, 96);
            this.txtDescripcio.MaxLength = 200;
            this.txtDescripcio.Name = "txtDescripcio";
            this.txtDescripcio.PuedeEstarVacio = true;
            this.txtDescripcio.Size = new System.Drawing.Size(350, 22);
            this.txtDescripcio.TabIndex = 4;
            this.txtDescripcio.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // lblFiliacio
            //
            this.lblFiliacio.AutoSize = true;
            this.lblFiliacio.Location = new System.Drawing.Point(24, 129);
            this.lblFiliacio.Name = "lblFiliacio";
            this.lblFiliacio.Size = new System.Drawing.Size(53, 16);
            this.lblFiliacio.TabIndex = 5;
            this.lblFiliacio.Text = "Filiació:";
            //
            // cmbFiliacio
            //
            this.cmbFiliacio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiliacio.Location = new System.Drawing.Point(140, 126);
            this.cmbFiliacio.Name = "cmbFiliacio";
            this.cmbFiliacio.Size = new System.Drawing.Size(220, 24);
            this.cmbFiliacio.TabIndex = 6;
            //
            // lblCategoria
            //
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(24, 159);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(70, 16);
            this.lblCategoria.TabIndex = 7;
            this.lblCategoria.Text = "Categoria:";
            //
            // cmbCategoria
            //
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Location = new System.Drawing.Point(140, 156);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(220, 24);
            this.cmbCategoria.TabIndex = 8;
            //
            // frmSpaceShipsTypes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.cmbFiliacio);
            this.Controls.Add(this.lblFiliacio);
            this.Controls.Add(this.txtDescripcio);
            this.Controls.Add(this.lblDescripcio);
            this.Controls.Add(this.txtCodi);
            this.Controls.Add(this.lblCodi);
            this.Name = "frmSpaceShipsTypes";
            this.Text = "SpaceShipTypes";
            this.Controls.SetChildIndex(this.lblCodi, 0);
            this.Controls.SetChildIndex(this.txtCodi, 0);
            this.Controls.SetChildIndex(this.lblDescripcio, 0);
            this.Controls.SetChildIndex(this.txtDescripcio, 0);
            this.Controls.SetChildIndex(this.lblFiliacio, 0);
            this.Controls.SetChildIndex(this.cmbFiliacio, 0);
            this.Controls.SetChildIndex(this.lblCategoria, 0);
            this.Controls.SetChildIndex(this.cmbCategoria, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodi;
        private ProjecteSecureCoreS2AM.SWTextBox txtCodi;
        private System.Windows.Forms.Label lblDescripcio;
        private ProjecteSecureCoreS2AM.SWTextBox txtDescripcio;
        private System.Windows.Forms.Label lblFiliacio;
        private System.Windows.Forms.ComboBox cmbFiliacio;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
    }
}
