using System.Windows.Forms;
using System.Drawing;
using System;


namespace DataExtract.Forms.Controls
{
    public class TemplateActionButtonPanel : UserControl
    {

        private Button refreshButton, ExportButton, ImportButton, CancelButton, AcceptButton;
        private Action refreshCallback;
        private void InitializeInnerComponents()
        {
            refreshButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Rafraîchir"};
            refreshButton.AutoSize = true;

            ExportButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Exporter" };
            ExportButton.AutoSize = true;

            ImportButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Importer" };
            ImportButton.AutoSize = true;

            CancelButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Annuler" };
            CancelButton.AutoSize = true;

            AcceptButton = new Button() { Dock = DockStyle.None, Anchor = AnchorStyles.None, Text = "Accepter" };
            AcceptButton.AutoSize = true;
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
            templateActionsButtonLayout.Controls.Add(CancelButton, 4, 0);
            templateActionsButtonLayout.Controls.Add(AcceptButton, 5, 0);
            this.Controls.Add(templateActionsButtonLayout);
        }
    }
}
