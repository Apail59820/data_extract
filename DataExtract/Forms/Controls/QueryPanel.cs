using System.Windows.Forms;
using System.Drawing;
using System;
using Autodesk.Navisworks.Api;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DataExtract.Services;
using System.IO;
using System.Reflection;


namespace DataExtract.Forms.Controls
{
    public class QueryPanel : UserControl
    {

        private Button nextPageBtn, prevPageBtn, hideUpperSectionBtn;
        private Label pageCountLabel;
        private DataGridView propGrid;

        private Button loadTemplateBtn, saveTemplateBtn, editTemplateBtn, exportBtn, screenshotBtn, exportPlusBtn;
        private ToolTip toolTip;
        private int currentPageIndex = 0;
        private List<ModelItem> pagedItems = new List<ModelItem>();

        private void InitializeInnerComponents()
        {
            toolTip = new ToolTip
            {
                InitialDelay = 300,
                ReshowDelay = 100,
                AutoPopDelay = 5000,
                ShowAlways = true
            };

            nextPageBtn = new Button();
            nextPageBtn.Dock = DockStyle.None;
            nextPageBtn.Size = new Size(32, 32);

            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = "DataExtract.icons8-arrow-r-28.png";

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                        nextPageBtn.Image = Image.FromStream(stream);
                    else
                        MessageBox.Show("Ressource introuvable : " + resourceName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'image intégrée : " + ex.Message);
            }

            prevPageBtn = new Button();
            prevPageBtn.Dock = DockStyle.None;
            prevPageBtn.Size = new Size(32, 32);

            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = "DataExtract.icons8-arrow-l-28.png";

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                        prevPageBtn.Image = Image.FromStream(stream);
                    else
                        MessageBox.Show("Ressource introuvable : " + resourceName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'image intégrée : " + ex.Message);
            }

            hideUpperSectionBtn = new Button();
            hideUpperSectionBtn.Dock = DockStyle.None;
            hideUpperSectionBtn.Size = new Size(32, 32);

            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = "DataExtract.icons8-shown-28.png";

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                        hideUpperSectionBtn.Image = Image.FromStream(stream);
                    else
                        MessageBox.Show("Ressource introuvable : " + resourceName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'image intégrée : " + ex.Message);
            }


            Size uniformButtonSize = new Size(150, 32);

            loadTemplateBtn = new Button() { Text = "Charger Template" };
            loadTemplateBtn.Size = uniformButtonSize;
            loadTemplateBtn.Click += (s, e) =>
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Filter = "Fichier JSON (*.json)|*.json";
                    dlg.Title = "Charger un template";

                    if(dlg.ShowDialog() == DialogResult.OK)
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

            saveTemplateBtn = new Button() { Text = "Sauvegarder" };
            saveTemplateBtn.Size = uniformButtonSize;
            saveTemplateBtn.Click += (s, e) =>
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Filter = "Fichier JSON (*.json)|*.json";
                    dlg.Title = "Sauvegarder le template";

                    if(dlg.ShowDialog() == DialogResult.OK)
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

            editTemplateBtn = new Button() { Text = "Editer Template" };
            editTemplateBtn.Size = uniformButtonSize;
            editTemplateBtn.Click += (s, e) =>
            {
                using (var form = new EditTemplateForm())
                {
                    form.ShowDialog();
                }
            };

            exportBtn = new Button() { Text = "Exporter en CSV" };
            exportBtn.Size = uniformButtonSize;
            exportBtn.Click += (s, e) =>
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Filter = "Fichiers CSV (*.csv)|*.csv";
                    dlg.Title = "Exporter au format CSV";
                    
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            var items = pagedItems;
                            var template = TemplateManager.GetTemplate();

                            ExportService.ExportSelectionToCsv(dlg.FileName, items, template);
                            MessageBox.Show("Export terminé avec succès.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erreur lors de l'enregistrement du fichier csv : " + ex.Message);
                        }
                    }
                }
            };

            screenshotBtn = new Button() { Text = "Image unique" };
            screenshotBtn.Size = uniformButtonSize;

            exportPlusBtn = new Button() { Text = "Export CSV +" };
            exportPlusBtn.Size = uniformButtonSize;

            nextPageBtn.Click += (s, e) =>
            {
                if (pagedItems.Count > 0 && currentPageIndex < pagedItems.Count - 1)
                {
                    currentPageIndex++;
                    UpdatePage();
                }
            };

            prevPageBtn.Click += (s, e) =>
            {
                if (pagedItems.Count > 0 && currentPageIndex > 0)
                {
                    currentPageIndex--;
                    UpdatePage();
                }
            };


            pageCountLabel = new Label();
            pageCountLabel.Text = "0 / 0";
            pageCountLabel.Dock = DockStyle.Fill;
            pageCountLabel.TextAlign = ContentAlignment.MiddleCenter;
            pageCountLabel.AutoSize = true;

            propGrid = new DataGridView();
            propGrid.Dock = DockStyle.Fill;
            propGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            propGrid.AllowUserToAddRows = false;
            propGrid.RowHeadersVisible = false;
            propGrid.ColumnHeadersVisible = true;

            propGrid.Columns.Clear();
            propGrid.Columns.Add("Property", "Propriétés");
            propGrid.Columns.Add("Value", "Valeurs");

            foreach( DataGridViewRow row in propGrid.Rows )
            {
                string prop = row.Cells[0].Value?.ToString();
                if(!string.IsNullOrEmpty(prop) && string.IsNullOrEmpty(row.Cells[1].Value?.ToString()))
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                }
            }

            toolTip.SetToolTip(loadTemplateBtn, "Charger un template (.json) dans le template courant.");
            toolTip.SetToolTip(saveTemplateBtn, "Enregistre le template courant dans un fichier .json");
            toolTip.SetToolTip(editTemplateBtn, "Configurer le template actuel.");
            toolTip.SetToolTip(exportBtn, "Exporter les éléments sélectionnés au format CSV.");
            toolTip.SetToolTip(screenshotBtn, "Prendre une capture d'écran de la vue actuelle.");
        }

        private TableLayoutPanel CreatePaginationSection()
        {
            TableLayoutPanel paginationLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 7,
            };

            paginationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            paginationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            paginationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            paginationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            paginationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            paginationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5F));
            paginationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            paginationLayout.Controls.Add(prevPageBtn, 1, 0);
            paginationLayout.Controls.Add(nextPageBtn, 2, 0);
            paginationLayout.Controls.Add(pageCountLabel, 3, 0);
            paginationLayout.Controls.Add(hideUpperSectionBtn, 5, 0);

             
            return paginationLayout;
        }

        private TableLayoutPanel CreateQuerySection()
        {
            TableLayoutPanel querySectionPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2
            };

            querySectionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            querySectionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            querySectionPanel.Controls.Add(propGrid, 0, 0);

            TableLayoutPanel buttonColum = new TableLayoutPanel();
            buttonColum.RowCount = 6;
            buttonColum.ColumnCount = 1;
            buttonColum.Dock = DockStyle.Top;
            buttonColum.AutoSize = true;
            buttonColum.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            buttonColum.RowStyles.Clear();
            for (int i = 0; i < buttonColum.RowCount; i++)
            {
                buttonColum.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            buttonColum.Controls.Add(loadTemplateBtn, 0, 0);
            buttonColum.Controls.Add(saveTemplateBtn, 0, 1);
            buttonColum.Controls.Add(editTemplateBtn, 0, 2);
            buttonColum.Controls.Add(exportBtn, 0, 3);
            buttonColum.Controls.Add(screenshotBtn, 0, 4);

            querySectionPanel.Controls.Add(buttonColum, 1, 0);

            return querySectionPanel;
        }

        private void UpdatePage()
        {
            if (propGrid == null || propGrid.Columns.Count == 0)
                return;

            if (pagedItems.Count == 0 || currentPageIndex >= pagedItems.Count)
            {
                pageCountLabel.Text = "0 / 0";
                propGrid.Rows.Clear();
                return;
            }

            var item = pagedItems[currentPageIndex];

            propGrid.Rows.Clear();

            var template = TemplateManager.GetTemplate();

            var categories = item.PropertyCategories;

            foreach (var category in categories)
            {
                string catName = category.DisplayName;

                if (!template.ContainsKey(catName))
                    continue;

                var templateProps = template[catName];
                var displayedProps = new List<(string, string)>();

                foreach(var prop in category.Properties)
                {
                    if(prop.Value.IsDisplayString && templateProps.Contains(prop.DisplayName))
                    {
                        displayedProps.Add((prop.DisplayName, prop.Value.ToDisplayString()));
                    }
                }

                if (displayedProps.Count > 0)
                {
                    int catRowIndex = propGrid.Rows.Add(catName, "");
                    var catRow = propGrid.Rows[catRowIndex];
                    catRow.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    catRow.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;

                    foreach(var (name, value) in displayedProps)
                    {
                        propGrid.Rows.Add(name, value);
                    }
                }
            }

            pageCountLabel.Text = $"{currentPageIndex + 1} / {pagedItems.Count}";
        }

        private void OnTemplateChanged(object sender, EventArgs e)
        {
            if (!IsHandleCreated || propGrid?.Columns.Count == 0)
                return;

            BeginInvoke((MethodInvoker)(() =>
            {
                UpdatePage();
            }));
        }
        public void AttachTemplateListener()
        {
            TemplateManager.TemplateChanged += OnTemplateChanged;
        }

        public QueryPanel ()
        {
            InitializeInnerComponents();
             
            Services.SelectionDataStore.SelectionChanged += (_, __) =>
            {
                pagedItems = Services.SelectionDataStore.GetSelectedItems().ToList();
                currentPageIndex = 0;

                if(propGrid.Columns.Count > 0)
                    UpdatePage();
            };

            TableLayoutPanel querySectionPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            querySectionPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            querySectionPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));

            var paginationSectionLayout = CreatePaginationSection();

            querySectionPanel.Controls.Add(paginationSectionLayout, 0, 0);

            var querySectionLayout = CreateQuerySection();

            querySectionPanel.Controls.Add(querySectionLayout, 0, 1);

            this.Controls.Add(querySectionPanel);
        }
    }
}
