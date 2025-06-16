using System;
using System.Windows.Forms;
using Autodesk.Navisworks.Api.Plugins;
using DataExtract.Forms;


namespace DataExtract
{

    [Plugin("Probim DataExtract+", "PRJX", ToolTip = "DataExtract+ Version 2026, Designed by Groupe-Projex. ")]
    public class DataExtract: AddInPlugin
    {
        public override int Execute(params string[] parameters)
        {
            if (Autodesk.Navisworks.Api.Application.ActiveDocument == null)
            {
                MessageBox.Show("Aucun modèle n'est chargé.");
                return 0;
            }

            using (var form = new MainForm())
            {
                form.ShowDialog();
            }

            return 0;
        }
    }
}
