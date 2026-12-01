using ProjecteSecureCoreS2AM;

namespace SpaceShipCategories
{
    public partial class frmSpaceShipsCategories : frmBase
    {
        public frmSpaceShipsCategories()
        {
            InitializeComponent();
            Tabla = "SpaceShipCategories";
        }

        protected override void ConfigurarDGV()
        {
            base.ConfigurarDGV();
            dgvDatos.Columns["CodeSpaceShipCategory"].HeaderText = "Codi";
            dgvDatos.Columns["DescSpaceShipCategory"].HeaderText = "Descripció";
        }
    }
}
