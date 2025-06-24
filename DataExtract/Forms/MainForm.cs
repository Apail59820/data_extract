using System.Windows.Forms;
using DataExtract.Forms.Controls;
using System.Drawing;
using System.IO;
using System.Reflection;
using System;

namespace DataExtract.Forms
{
    public partial class MainForm : Form
    {
        private Button aboutBtn;
        public MainForm()
        {
            aboutBtn = new Button();
            aboutBtn.Dock = DockStyle.None;
            aboutBtn.Size = new Size(28, 28);

            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = "DataExtract.icons8-info-28.png";

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                        aboutBtn.Image = Image.FromStream(stream);
                    else
                        MessageBox.Show("Ressource introuvable : " + resourceName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'image intégrée : " + ex.Message);
            }

            aboutBtn.Click += (s, e) =>
            {
                var aboutForm = new AboutForm();
                aboutForm.ShowDialog();
            };

            this.Text = "DataExtract+ 2026";
            this.Size = new Size(800, 900);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3
            };

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 32.5F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 62.5F));


            TableLayoutPanel AboutSectionPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2
            };

            AboutSectionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            AboutSectionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 95F));

            AboutSectionPanel.Controls.Add(aboutBtn, 0, 0);

            var selectionPanel = new SelectionPanel { Dock = DockStyle.Fill };
            var queryPanel = new QueryPanel { Dock = DockStyle.Fill };
            queryPanel.AttachTemplateListener();

            mainLayout.Controls.Add(AboutSectionPanel, 0, 0);
            mainLayout.Controls.Add(selectionPanel, 0, 1);
            mainLayout.Controls.Add(queryPanel, 0, 2);

            mainLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            this.Controls.Add(mainLayout);
        }
    }
}
