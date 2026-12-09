using ProjecteSecureCoreS2AM;

namespace SpaceShipsTypes
{
    public partial class frmSpaceShipsTypes : frmBase
    {
        public frmSpaceShipsTypes()
        {
            InitializeComponent();
            Tabla = "SpaceShipTypes";
        }

        protected override void ConfigurarDGV()
        {
            base.ConfigurarDGV();
            ConfigurarFK(cmbFiliacio, "Filiations", "idFiliation", "DescFiliations", "idFiliation");
            ConfigurarFK(cmbCategoria, "SpaceShipCategories", "idSpaceShipCategory", "DescSpaceShipCategory", "idSpaceShipCategory");
            dgvDatos.Columns["CodeSpaceShipType"].HeaderText = "Codi";
            dgvDatos.Columns["DescSpaceShipType"].HeaderText = "Descripció";
            dgvDatos.Columns["col_fk_idFiliation"].HeaderText = "Filiació";
            dgvDatos.Columns["col_fk_idSpaceShipCategory"].HeaderText = "Categoria";
        }
    }
}
