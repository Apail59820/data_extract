using System.Windows.Forms;
using System.Drawing;

namespace DataExtract.Forms
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Text = "À propos de DataExtract+";
            this.Size = new Size(520, 640);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10);

            // Layout principal
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                RowCount = 2,
                ColumnCount = 1
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));

            // Zone de texte
            var textBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = SystemColors.Control,
                Text =
@"Ceci est le plugin DataExtract+, développé par Groupe-Projex pour ProBim.

Ce plugin permet de lancer les jeux de recherche actuellement chargés dans Navisworks et d’afficher leurs propriétés.

Les propriétés à afficher peuvent être choisies dans une liste, puis sauvegardées ou chargées sous forme de template (fichier JSON).

Les propriétés peuvent être exportées dans un fichier CSV.

Crédits :
Groupe-Projex Software Developers
Kian Soltani
Paillart Amaury."
            };

            // Bouton Fermer
            var closeButton = new Button
            {
                Text = "Fermer",
                Anchor = AnchorStyles.None,
                AutoSize = true
            };
            closeButton.Click += (s, e) => this.Close();

            var buttonPanel = new Panel { Dock = DockStyle.Fill };
            buttonPanel.Controls.Add(closeButton);
            closeButton.Left = (buttonPanel.Width - closeButton.Width) / 2;
            closeButton.Top = 10;
            closeButton.Anchor = AnchorStyles.None;

            // Ajout au layout
            mainLayout.Controls.Add(textBox, 0, 0);
            mainLayout.Controls.Add(buttonPanel, 0, 1);

            this.Controls.Add(mainLayout);
        }
    }
}
