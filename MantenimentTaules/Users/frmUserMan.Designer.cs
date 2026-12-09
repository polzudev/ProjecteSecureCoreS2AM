namespace Users
{
    partial class frmUserMan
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
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new ProjecteSecureCoreS2AM.SWTextBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new ProjecteSecureCoreS2AM.SWTextBox();
            this.lblRang = new System.Windows.Forms.Label();
            this.cmbRang = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblPlaneta = new System.Windows.Forms.Label();
            this.cmbPlaneta = new System.Windows.Forms.ComboBox();
            this.lblEspecie = new System.Windows.Forms.Label();
            this.cmbEspecie = new System.Windows.Forms.ComboBox();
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
            this.txtCodi.CampoBD = "CodeUser";
            this.txtCodi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.txtCodi.Location = new System.Drawing.Point(140, 66);
            this.txtCodi.MaxLength = 12;
            this.txtCodi.Name = "txtCodi";
            this.txtCodi.PuedeEstarVacio = false;
            this.txtCodi.Size = new System.Drawing.Size(150, 22);
            this.txtCodi.TabIndex = 2;
            this.txtCodi.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // lblNom
            //
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(24, 99);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(38, 16);
            this.lblNom.TabIndex = 3;
            this.lblNom.Text = "Nom:";
            //
            // txtNom
            //
            this.txtNom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.txtNom.CampoBD = "UserName";
            this.txtNom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.txtNom.Location = new System.Drawing.Point(140, 96);
            this.txtNom.MaxLength = 100;
            this.txtNom.Name = "txtNom";
            this.txtNom.PuedeEstarVacio = false;
            this.txtNom.Size = new System.Drawing.Size(300, 22);
            this.txtNom.TabIndex = 4;
            this.txtNom.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // lblLogin
            //
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(24, 129);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(43, 16);
            this.lblLogin.TabIndex = 5;
            this.lblLogin.Text = "Login:";
            //
            // txtLogin
            //
            this.txtLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.txtLogin.CampoBD = "Login";
            this.txtLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.txtLogin.Location = new System.Drawing.Point(140, 126);
            this.txtLogin.MaxLength = 12;
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.PuedeEstarVacio = false;
            this.txtLogin.Size = new System.Drawing.Size(150, 22);
            this.txtLogin.TabIndex = 6;
            this.txtLogin.Tipo = ProjecteSecureCoreS2AM.TipoDato.Texto;
            //
            // lblRang
            //
            this.lblRang.AutoSize = true;
            this.lblRang.Location = new System.Drawing.Point(520, 69);
            this.lblRang.Name = "lblRang";
            this.lblRang.Size = new System.Drawing.Size(42, 16);
            this.lblRang.TabIndex = 7;
            this.lblRang.Text = "Rang:";
            //
            // cmbRang
            //
            this.cmbRang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRang.Location = new System.Drawing.Point(620, 66);
            this.cmbRang.Name = "cmbRang";
            this.cmbRang.Size = new System.Drawing.Size(220, 24);
            this.cmbRang.TabIndex = 8;
            //
            // lblCategoria
            //
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(520, 99);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(70, 16);
            this.lblCategoria.TabIndex = 9;
            this.lblCategoria.Text = "Categoria:";
            //
            // cmbCategoria
            //
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Location = new System.Drawing.Point(620, 96);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(220, 24);
            this.cmbCategoria.TabIndex = 10;
            //
            // lblPlaneta
            //
            this.lblPlaneta.AutoSize = true;
            this.lblPlaneta.Location = new System.Drawing.Point(520, 129);
            this.lblPlaneta.Name = "lblPlaneta";
            this.lblPlaneta.Size = new System.Drawing.Size(58, 16);
            this.lblPlaneta.TabIndex = 11;
            this.lblPlaneta.Text = "Planeta:";
            //
            // cmbPlaneta
            //
            this.cmbPlaneta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlaneta.Location = new System.Drawing.Point(620, 126);
            this.cmbPlaneta.Name = "cmbPlaneta";
            this.cmbPlaneta.Size = new System.Drawing.Size(220, 24);
            this.cmbPlaneta.TabIndex = 12;
            //
            // lblEspecie
            //
            this.lblEspecie.AutoSize = true;
            this.lblEspecie.Location = new System.Drawing.Point(520, 159);
            this.lblEspecie.Name = "lblEspecie";
            this.lblEspecie.Size = new System.Drawing.Size(59, 16);
            this.lblEspecie.TabIndex = 13;
            this.lblEspecie.Text = "Espècie:";
            //
            // cmbEspecie
            //
            this.cmbEspecie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEspecie.Location = new System.Drawing.Point(620, 156);
            this.cmbEspecie.Name = "cmbEspecie";
            this.cmbEspecie.Size = new System.Drawing.Size(220, 24);
            this.cmbEspecie.TabIndex = 14;
            //
            // frmUserMan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.cmbEspecie);
            this.Controls.Add(this.lblEspecie);
            this.Controls.Add(this.cmbPlaneta);
            this.Controls.Add(this.lblPlaneta);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.cmbRang);
            this.Controls.Add(this.lblRang);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtCodi);
            this.Controls.Add(this.lblCodi);
            this.Name = "frmUserMan";
            this.Text = "Users";
            this.Controls.SetChildIndex(this.lblCodi, 0);
            this.Controls.SetChildIndex(this.txtCodi, 0);
            this.Controls.SetChildIndex(this.lblNom, 0);
            this.Controls.SetChildIndex(this.txtNom, 0);
            this.Controls.SetChildIndex(this.lblLogin, 0);
            this.Controls.SetChildIndex(this.txtLogin, 0);
            this.Controls.SetChildIndex(this.lblRang, 0);
            this.Controls.SetChildIndex(this.cmbRang, 0);
            this.Controls.SetChildIndex(this.lblCategoria, 0);
            this.Controls.SetChildIndex(this.cmbCategoria, 0);
            this.Controls.SetChildIndex(this.lblPlaneta, 0);
            this.Controls.SetChildIndex(this.cmbPlaneta, 0);
            this.Controls.SetChildIndex(this.lblEspecie, 0);
            this.Controls.SetChildIndex(this.cmbEspecie, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodi;
        private ProjecteSecureCoreS2AM.SWTextBox txtCodi;
        private System.Windows.Forms.Label lblNom;
        private ProjecteSecureCoreS2AM.SWTextBox txtNom;
        private System.Windows.Forms.Label lblLogin;
        private ProjecteSecureCoreS2AM.SWTextBox txtLogin;
        private System.Windows.Forms.Label lblRang;
        private System.Windows.Forms.ComboBox cmbRang;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblPlaneta;
        private System.Windows.Forms.ComboBox cmbPlaneta;
        private System.Windows.Forms.Label lblEspecie;
        private System.Windows.Forms.ComboBox cmbEspecie;
    }
}
