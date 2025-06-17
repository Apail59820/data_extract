using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System;


namespace DataExtract.Forms.Controls
{
    public class TemplatesPanel : UserControl
    {
        private Label propertiesLabel, currentTemplateLabel;
        private DataGridView propertiesGridView, currentTemplateGridView;
        private Button transferToCurrentTemplateButton, removeFromCurrentTemplateButton;

        private readonly Dictionary<string, List<string>> templateStructure = new Dictionary<string, List<string>>();

        private void RefreshTemplateGrid()
        {
            currentTemplateGridView.Rows.Clear();

            foreach (var kvp in templateStructure)
            {
                int catRowIndex = currentTemplateGridView.Rows.Add(kvp.Key);
                var catRow = currentTemplateGridView.Rows[catRowIndex];
                catRow.DefaultCellStyle.Font = new Font(currentTemplateGridView.Font, FontStyle.Bold);
                catRow.DefaultCellStyle.BackColor = Color.LightGray;

                foreach (var prop in kvp.Value)
                {
                    currentTemplateGridView.Rows.Add("    " + prop);
                }
            }
        }
        
        private void InitializeInnerComponents()
        {
            propertiesLabel = new Label() { Text = "Propriétés"};
            propertiesLabel.Dock = DockStyle.Top;
            propertiesLabel.TextAlign = ContentAlignment.MiddleLeft;

            currentTemplateLabel = new Label() { Text = "Template courrant" };
            currentTemplateLabel.Dock = DockStyle.Top;
            currentTemplateLabel.TextAlign = ContentAlignment.MiddleLeft;

            propertiesGridView = new DataGridView();
            propertiesGridView.Dock = DockStyle.Fill;
            propertiesGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            propertiesGridView.AllowUserToAddRows = false;
            propertiesGridView.RowHeadersVisible = false;
            propertiesGridView.ColumnHeadersVisible = false;
            propertiesGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            propertiesGridView.MultiSelect = true;

            propertiesGridView.Columns.Add("Property", "Propriétés");

            currentTemplateGridView = new DataGridView();
            currentTemplateGridView.Dock = DockStyle.Fill;
            currentTemplateGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            currentTemplateGridView.AllowUserToAddRows = false;
            currentTemplateGridView.RowHeadersVisible = false;
            currentTemplateGridView.ColumnHeadersVisible = false;

            currentTemplateGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            currentTemplateGridView.MultiSelect = true;

            currentTemplateGridView.Columns.Add("Property", "Propriétés du template courrant");

            transferToCurrentTemplateButton = new Button() { Text = ">" };
            transferToCurrentTemplateButton.Dock = DockStyle.None;
            transferToCurrentTemplateButton.Size = new Size(28, 28);

            transferToCurrentTemplateButton.Click += (s, e) =>
            {
                if (propertiesGridView.SelectedRows.Count == 0)
                    return;

                foreach (DataGridViewRow row in propertiesGridView.SelectedRows)
                {
                    string fullValue = row.Cells[0].Value?.ToString()?.Trim();
                    if (string.IsNullOrEmpty(fullValue)) continue;

                    var parts = fullValue.Trim().Split(new[] { " > " }, StringSplitOptions.None);
                    
                    if (parts.Length != 2) continue;

                    string category = parts[0];
                    string prop = parts[1];

                    if(!templateStructure.ContainsKey(category))
                        templateStructure[category] = new List<string>();

                    if (!templateStructure[category].Contains(prop))
                        templateStructure[category].Add(prop);
                }

                RefreshTemplateGrid();
            };

            removeFromCurrentTemplateButton = new Button() { Text = "<" };
            removeFromCurrentTemplateButton.Dock = DockStyle.None;
            removeFromCurrentTemplateButton.Size = new Size(28, 28);

            removeFromCurrentTemplateButton.Click += (s, e) =>
            {
                if (currentTemplateGridView.SelectedRows.Count == 0)
                    return;

                List<(string category, string prop)> toRemove = new List<(string category, string prop)>();

                string currentCategory = null;

                foreach (DataGridViewRow row in currentTemplateGridView.SelectedRows)
                {
                    string value = row.Cells[0].Value?.ToString()?.Trim();
                    string untrimmed_value = row.Cells[0].Value?.ToString();

                    if (string.IsNullOrEmpty(value)) continue;

                    if (!untrimmed_value.StartsWith("    ")) continue;

                    string prop = value.Trim();
                    if (currentCategory == null)
                    {
                        int rowIndex = row.Index;
                        while (--rowIndex >= 0)
                        {
                            var previousRowValue = currentTemplateGridView.Rows[rowIndex].Cells[0].Value?.ToString();
                            if(!string.IsNullOrEmpty(previousRowValue) && !previousRowValue.StartsWith("    "))
                            {
                                currentCategory = previousRowValue;
                                break;
                            }
                        }
                    }

                    if(currentCategory != null)
                    {
                        toRemove.Add((currentCategory, prop));
                    }

                    currentCategory = null;
                }

                foreach (var (category, prop) in toRemove)
                {
                    if (templateStructure.ContainsKey(category))
                    {
                        templateStructure[category].Remove(prop);
                        if (templateStructure[category].Count == 0)
                            templateStructure.Remove(category);
                    }
                }


                RefreshTemplateGrid();
            };

            propertiesGridView.ReadOnly = true;
            currentTemplateGridView.ReadOnly = true;
            
        }

        private TableLayoutPanel CreatePropertiesTableLayout()
        {
            TableLayoutPanel propertiesTablePanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
            };
            propertiesTablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            propertiesTablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 95F));

            propertiesTablePanel.Controls.Add(propertiesLabel, 0, 0);
            propertiesTablePanel.Controls.Add(propertiesGridView, 0, 1);  

            return propertiesTablePanel;
        }

        private TableLayoutPanel CreateTransferButtonsLayout()
        {
            var centerButtonsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
            };
            centerButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            centerButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            centerButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));

            var transferButtonsPanel = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                Anchor = AnchorStyles.None,
            };

            transferButtonsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            transferButtonsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            transferToCurrentTemplateButton.Anchor = AnchorStyles.None;
            removeFromCurrentTemplateButton.Anchor = AnchorStyles.None;

            transferButtonsPanel.Controls.Add(transferToCurrentTemplateButton, 0, 0);
            transferButtonsPanel.Controls.Add(removeFromCurrentTemplateButton, 0, 1);

            centerButtonsPanel.Controls.Add(transferButtonsPanel, 1, 0);

            return centerButtonsPanel;
        }


        private TableLayoutPanel CreateCurrentTemplateLayout()
        {
            TableLayoutPanel currentTemplatePanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };

            currentTemplatePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            currentTemplatePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 95F));

            currentTemplatePanel.Controls.Add(currentTemplateLabel, 0, 0);
            currentTemplatePanel.Controls.Add(currentTemplateGridView, 0, 1);

            return currentTemplatePanel;
        }

        public void LoadAvailableProperties()
        {
            try
            {
                propertiesGridView.Rows.Clear();

                var selectedItems = Services.SelectionDataStore.GetSelectedItems();

                if (selectedItems == null || !selectedItems.Any())
                    return;

                var categoryMap = new Dictionary<string, HashSet<string>>();

                foreach (var item in selectedItems)
                {
                    foreach (var category in item.PropertyCategories)
                    {
                        if (!categoryMap.ContainsKey(category.DisplayName))
                            categoryMap[category.DisplayName] = new HashSet<string>();

                        foreach (var prop in category.Properties)
                        {
                            categoryMap[category.DisplayName].Add(prop.DisplayName);
                        }
                    }
                }

                foreach (var kvp in categoryMap)
                {
                    string categoryName = kvp.Key;
                    var props = kvp.Value;

                    int catRowIndex = propertiesGridView.Rows.Add(categoryName);
                    var catRow = propertiesGridView.Rows[catRowIndex];
                    catRow.DefaultCellStyle.Font = new Font(propertiesGridView.Font, FontStyle.Bold);
                    catRow.DefaultCellStyle.BackColor = Color.LightGray;

                    foreach (var propName in props)
                    {
                        string fullProp = $"{categoryName} > {propName}";
                        propertiesGridView.Rows.Add("    " + fullProp);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des propriétés :\n{ex.Message}", "Erreur");
            }
        }



        public TemplatesPanel()
        {
            try
            {
                try
                {
                    InitializeInnerComponents();
                }
                catch(Exception ex) { MessageBox.Show("Erreur dans InitializeInnerComponents:\n" + ex.Message); }
                

                try
                {
                    Services.SelectionDataStore.SelectionChanged += (_, __) =>
                    {
                        if (IsHandleCreated)
                        {
                            BeginInvoke((MethodInvoker)(() =>
                            {
                                try
                                {
                                    LoadAvailableProperties();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Erreur dans LoadAvailableProperties:\n{ex.Message}", "Exception");
                                }
                            }));
                        }
                        LoadAvailableProperties();
                    };
                }
                catch (Exception ex) { MessageBox.Show("Erreur dans l'inscription à SelectionChanged:\n" + ex.Message); }


                TableLayoutPanel mainLayout = null;
                TableLayoutPanel propertiesTableLayout = null;
                TableLayoutPanel transferButtonsLayout = null;
                TableLayoutPanel currentTemplateLayout = null;

                try { mainLayout = new TableLayoutPanel(); }
                catch (Exception ex) { MessageBox.Show("Erreur sur mainLayout:\n" + ex.Message); }

                try { propertiesTableLayout = CreatePropertiesTableLayout(); }
                catch (Exception ex) { MessageBox.Show("Erreur dans CreatePropertiesTableLayout:\n" + ex.Message); }

                try { transferButtonsLayout = CreateTransferButtonsLayout  (); }
                catch (Exception ex) { MessageBox.Show("Erreur dans CreateTransferButtonsLayout:\n" + ex.Message); }

                try { currentTemplateLayout = CreateCurrentTemplateLayout(); }
                catch (Exception ex) { MessageBox.Show("Erreur dans CreateCurrentTemplateLayout:\n" + ex.Message); }

                try
                {
                    mainLayout.ColumnCount = 3;
                    mainLayout.Dock = DockStyle.Fill;
                    mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
                    mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
                    mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

                    mainLayout.Controls.Add(propertiesTableLayout, 0, 0);
                    mainLayout.Controls.Add(transferButtonsLayout, 1, 0);
                    mainLayout.Controls.Add(currentTemplateLayout, 2, 0);

                    this.Controls.Add(mainLayout);
                }
                catch (Exception ex) { MessageBox.Show("Erreur dans la disposition des layouts:\n" + ex.Message ); }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur dans le constructeur TemplatesPanel :\n{ex.Message}", "Erreur critique");
            }
            
        }
    }
}
