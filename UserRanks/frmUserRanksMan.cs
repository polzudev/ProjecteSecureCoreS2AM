using ProjecteSecureCoreS2AM;

namespace UserRanks
{
    /// <summary>
    /// Manteniment de la taula UserRanks.
    /// Hereta de frmBase, que ja fa el CRUD amb ADO.NET i DataSets
    /// (botons Nou, Desar, Cancel·lar i Eliminar).
    /// Només cal indicar la taula i posar els SWTextBox amb el seu CampoBD.
    /// </summary>
    public partial class frmUserRanksMan : frmBase
    {
        public frmUserRanksMan()
        {
            InitializeComponent();
            Tabla = "UserRanks";
        }

        private void frmUserRanksMan_Load(object sender, System.EventArgs e)
        {

        }
    }
}
