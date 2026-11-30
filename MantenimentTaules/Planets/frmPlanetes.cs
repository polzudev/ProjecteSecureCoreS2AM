using ProjecteSecureCoreS2AM;

namespace Planets
{
    public partial class frmPlanetes : frmBase
    {
        public frmPlanetes()
        {
            InitializeComponent();
            Tabla = "Planets";
        }

        protected override void ConfigurarDGV()
        {
            base.ConfigurarDGV();
            ConfigurarFK(cmbSector, "Sectors", "idSector", "DescSector", "idSector");
            ConfigurarFK(cmbFiliation, "Filiations", "idFiliation", "DescFiliations", "idFiliation");
            ConfigurarFK(cmbSpecie, "Species", "idSpecie", "DescSpecie", "idNatives");
        }
    }
}
