using ProjecteSecureCoreS2AM;

namespace SpaceShipCategories
{
    public partial class frmSpaceShipsCategoriesMan : frmBase
    {
        public frmSpaceShipsCategoriesMan()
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
