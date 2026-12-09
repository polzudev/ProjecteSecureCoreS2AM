using ProjecteSecureCoreS2AM;

namespace UserCategories
{
    /// <summary>
    /// Manteniment de la taula UserCategories.
    /// Hereta de frmBase, que ja fa el CRUD amb ADO.NET i DataSets
    /// (botons Nou, Desar, Cancel·lar i Eliminar).
    /// Només cal indicar la taula i posar els SWTextBox amb el seu CampoBD.
    /// </summary>
    public partial class frmUserCategoriesMan : frmBase
    {
        public frmUserCategoriesMan()
        {
            InitializeComponent();
            Tabla = "UserCategories";
        }

        private void frmUserCategoriesMan_Load(object sender, System.EventArgs e)
        {

        }
    }
}
