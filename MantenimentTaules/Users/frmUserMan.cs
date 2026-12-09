using System.Data;
using ProjecteSecureCoreS2AM;

namespace Users
{
    public partial class frmUserMan : frmBase
    {
        public frmUserMan()
        {
            InitializeComponent();
            Tabla = "Users";
        }

        protected override void ConfigurarDGV()
        {
            base.ConfigurarDGV();
            ConfigurarFK(cmbRang, "UserRanks", "idUserRank", "DescRank", "idUserRank");
            ConfigurarFK(cmbCategoria, "UserCategories", "idUserCategory", "DescCategory", "idUserCategory");
            ConfigurarFK(cmbPlaneta, "Planets", "idPlanet", "DescPlanet", "idPlanet");
            ConfigurarFK(cmbEspecie, "Species", "idSpecie", "DescSpecie", "idSpecie");

            // Password, Salt i Photo no es mostren a la graella
            dgvDatos.Columns["Password"].Visible = false;
            dgvDatos.Columns["Salt"].Visible = false;
            dgvDatos.Columns["Photo"].Visible = false;

            // Un usuari nou comença amb la paraula de pas inicial en clar (sprint 52).
            // El primer cop que entri, el login l'obligarà a canviar-la.
            DataTable taula = (DataTable)dgvDatos.DataSource;
            taula.Columns["Password"].DefaultValue = GestorPasswords.PasswordInicial;

            dgvDatos.Columns["CodeUser"].HeaderText = "Codi";
            dgvDatos.Columns["UserName"].HeaderText = "Nom";
            dgvDatos.Columns["Login"].HeaderText = "Login";
            dgvDatos.Columns["col_fk_idUserRank"].HeaderText = "Rang";
            dgvDatos.Columns["col_fk_idUserCategory"].HeaderText = "Categoria";
            dgvDatos.Columns["col_fk_idPlanet"].HeaderText = "Planeta";
            dgvDatos.Columns["col_fk_idSpecie"].HeaderText = "Espècie";
        }
    }
}
