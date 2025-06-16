using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;


namespace DataExtract.Forms.Controls
{
    public class TemplatesPanel : UserControl
    {
        private Label propertiesLabel, currentTemplateLabel;
        private DataGridView propertiesGridView, currentTemplateGridView;
        private Button transferToCurrentTemplateButton, removeFromCurrentTemplateButton;
        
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

            propertiesGridView.Columns.Add("Property", "Propriétés");

            currentTemplateGridView = new DataGridView();
            currentTemplateGridView.Dock = DockStyle.Fill;
            currentTemplateGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            currentTemplateGridView.AllowUserToAddRows = false;
            currentTemplateGridView.RowHeadersVisible = false;
            currentTemplateGridView.ColumnHeadersVisible = false;

            currentTemplateGridView.Columns.Add("Property", "Propriétés du template courrant");

            transferToCurrentTemplateButton = new Button() { Text = ">" };
            transferToCurrentTemplateButton.Dock = DockStyle.None;
            transferToCurrentTemplateButton.Size = new Size(28, 28);

            removeFromCurrentTemplateButton = new Button() { Text = "<" };
            removeFromCurrentTemplateButton.Dock = DockStyle.None;
            removeFromCurrentTemplateButton.Size = new Size(28, 28);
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
            propertiesGridView.Rows.Clear();

            var selectedItems = Services.SelectionDataStore.GetSelectedItems();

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
                    propertiesGridView.Rows.Add("    " + propName); 
                }
            }
        }



        public TemplatesPanel()
        {
            InitializeInnerComponents();

            Services.SelectionDataStore.SelectionChanged += (_, __) =>
            {
                LoadAvailableProperties();
                MessageBox.Show("Hmm y'a un changement");
            };
               
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            var propertiesTableLayout = CreatePropertiesTableLayout();
            var transerButtonsLayout = CreateTransferButtonsLayout();
            var currentTemplateLayout = CreateCurrentTemplateLayout();

            mainLayout.Controls.Add(propertiesTableLayout, 0, 0);
            mainLayout.Controls.Add(transerButtonsLayout, 1, 0);
            mainLayout.Controls.Add(currentTemplateLayout, 2, 0);

            this.Controls.Add(mainLayout);
        }
    }
}
