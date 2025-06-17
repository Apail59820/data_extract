using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataExtract.Forms.Controls;

namespace DataExtract.Forms
{
    public partial class EditTemplateForm : Form
    {
        public EditTemplateForm()
        {
            this.Text = "Editer un template";
            this.Size = new System.Drawing.Size(1300, 700);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));

            var templatesPanel = new TemplatesPanel { Dock = DockStyle.Fill };
            var templatesActionsButtons = new TemplateActionButtonPanel { Dock = DockStyle.Fill };

            templatesActionsButtons.SetRefreshFunction(templatesPanel.LoadAvailableProperties);
            templatesPanel.LoadAvailableProperties();

            mainLayout.Controls.Add(templatesPanel, 0, 0);
            mainLayout.Controls.Add(templatesActionsButtons, 0, 1); 

            mainLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            this.Controls.Add(mainLayout);
        }
    }
}
