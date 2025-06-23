using System.Windows.Forms;
using DataExtract.Forms.Controls;

namespace DataExtract.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            this.Text = "DataExtract+ 2026";
            this.Size = new System.Drawing.Size(800, 900);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));

            
            var selectionPanel = new SelectionPanel { Dock = DockStyle.Fill };
            var queryPanel = new QueryPanel { Dock = DockStyle.Fill };
            queryPanel.AttachTemplateListener();

            mainLayout.Controls.Add(selectionPanel, 0, 0);
            mainLayout.Controls.Add(queryPanel, 0, 1);

            mainLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            this.Controls.Add(mainLayout);
        }
    }
}
