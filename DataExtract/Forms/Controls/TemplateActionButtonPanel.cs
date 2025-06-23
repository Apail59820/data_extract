using System.Windows.Forms;
using System.Drawing;
using System;
using DataExtract.Services;


namespace DataExtract.Forms.Controls
{
    public class TemplateActionButtonPanel : UserControl
    {

        private Button refreshButton, ExportButton, ImportButton, AcceptButton;
        private Action refreshCallback;
        private ToolTip toolTip;
        private void InitializeInnerComponents()
        {
            toolTip = new ToolTip();

            refreshButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Rafraîchir"};
            refreshButton.AutoSize = true;

            ExportButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Exporter" };
            ExportButton.AutoSize = true;

            ExportButton.Click += (s, e) =>
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Filter = "Fichier JSON (*.json)|*.json";
                    dlg.Title = "Sauvegarder le template";

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            TemplateManager.SaveToFile(dlg.FileName);
                            MessageBox.Show("Template sauvegardé avec succès.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erreur lors de la sauvegarde : " + ex.Message);
                        }
                    }
                }
            };

            ImportButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Importer" };
            ImportButton.AutoSize = true;
            ImportButton.Click += (s, e) =>
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Filter = "Fichier JSON (*.json)|*.json";
                    dlg.Title = "Charger un template";

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            TemplateManager.LoadFromFile(dlg.FileName);
                            MessageBox.Show("Template chargé avec succès.");
                        }
                        catch (Exception ex)
                        {
                            // Todo : fix that IMPOSSIBLE error
                            //MessageBox.Show("Erreur lors du chargement : " + ex.Message);
                        }
                    }
                }
            };


            AcceptButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Accepter" };
            AcceptButton.AutoSize = true;

            toolTip.SetToolTip(refreshButton, "Rafraichis la liste des propriétés.");
            toolTip.SetToolTip(ExportButton, "Sauvegarde le template dans un fichier .Json\n Le fichier est uniquement supporté par les plugins Properties+ et DataExtract+");
            toolTip.SetToolTip(ImportButton, "Permet de charger un fichier .Json contenant un template de propriétés.\nSupporte uniquement les fichiers .Json générés via DataExtract+ ou PropertiesBim+");
            toolTip.SetToolTip(AcceptButton, "Sauvegarde les changements.");
        }

        public void SetRefreshFunction(Action _refreshCallback)
        {
            refreshCallback = _refreshCallback;
            refreshButton.Click += (s, e) =>
            {
                refreshCallback.Invoke();
            };
        }

        public TemplateActionButtonPanel()
        {
            InitializeInnerComponents();

            TableLayoutPanel templateActionsButtonLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6
            };
            templateActionsButtonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            templateActionsButtonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            templateActionsButtonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            templateActionsButtonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            templateActionsButtonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            templateActionsButtonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));

            templateActionsButtonLayout.Controls.Add(refreshButton, 0, 0);
            templateActionsButtonLayout.Controls.Add(ExportButton, 2, 0);
            templateActionsButtonLayout.Controls.Add(ImportButton, 3, 0);
            templateActionsButtonLayout.Controls.Add(AcceptButton, 5, 0);
            this.Controls.Add(templateActionsButtonLayout);
        }
    }
}
