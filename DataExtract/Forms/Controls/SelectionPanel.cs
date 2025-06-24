using System.Windows.Forms;
using System.Drawing;
using System;
using System.Linq;
using Autodesk.Navisworks.Api;
using System.Collections.Generic;
using DataExtract.Utils;
using System.Runtime.InteropServices;
using System.Reflection;
using System.IO;

namespace DataExtract.Forms.Controls
{
    public class SelectionPanel : UserControl
    {
        private CheckedListBox selectionList;
        private Button deleteButton, refreshButton, aboutButton, searchButton, getAllButton;
        private CheckBox hideSelectionCb;
        private ComboBox typeOfRequestCombo, requestScopeCombo;
        private ToolTip toolTip;

        private void LoadSelectionSets()
        {
            selectionList.Items.Clear();

            var sets = Services.SelectionSetService.GetSelectionSetNames();

            foreach (var set in sets)
            {
                selectionList.Items.Add(set, false);
            }
        }

        private IEnumerable<ModelItem> CollectAllDescendants(ModelItem item)
        {
            yield return item;
            foreach (var child in item.Children)
            {
                foreach (var descendant in CollectAllDescendants(child))
                {
                    yield return descendant;
                }
            }
        }

        private void ShowOnlySelectedItems()
        {
            var doc = Autodesk.Navisworks.Api.Application.ActiveDocument;
            var selectedItems = doc.CurrentSelection.SelectedItems?.ToList();

            if (selectedItems == null || selectedItems.Count == 0)
                return;

            var allItems = new List<ModelItem>();
            foreach (var root in doc.Models.RootItems)
            {
                allItems.AddRange(CollectAllDescendants(root));
            }

            var selectedSet = new HashSet<ModelItem>(selectedItems);

            var toHide = allItems.Where(item => !selectedSet.Contains(item)).ToList();

            doc.Models.SetHidden(toHide, true);
            doc.Models.SetHidden(selectedItems, false);
        }

        private void InitializeInnerComponents()
        {
            toolTip = new ToolTip
            {
                InitialDelay = 300,
                ReshowDelay = 100,
                AutoPopDelay = 5000,
                ShowAlways = true
            };


            deleteButton = new Button();
            deleteButton.Size = new Size(40, 40);
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.FlatAppearance.BorderSize = 0;
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = "DataExtract.icons8-close-40.png";

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                        deleteButton.Image = Image.FromStream(stream);
                    else
                        MessageBox.Show("Ressource introuvable : " + resourceName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'image intégrée : " + ex.Message);
            }
            deleteButton.BackColor = System.Drawing.Color.Transparent;
            deleteButton.ImageAlign = ContentAlignment.MiddleCenter;
            deleteButton.Anchor = AnchorStyles.None;

            deleteButton.Click += (s, e) =>
            {
                selectionList.Items.Clear();
            };

            refreshButton = new Button();
            refreshButton.Size = new Size(40, 40);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderSize = 0;
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = "DataExtract.icons8-refresh-40.png"; 

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                        refreshButton.Image = Image.FromStream(stream);
                    else
                        MessageBox.Show("Ressource introuvable : " + resourceName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'image intégrée : " + ex.Message);
            }
            refreshButton.BackColor = System.Drawing.Color.Transparent;
            refreshButton.ImageAlign = ContentAlignment.MiddleCenter;
            refreshButton.Anchor = AnchorStyles.None;

            refreshButton.Click += (s, e) =>
            {
                LoadSelectionSets();
            };

            searchButton = new Button() { Text = "Chercher", Dock = DockStyle.None};
            searchButton.AutoSize = true;

            searchButton.Click += (s, e) =>
            {
                try
                {
                    var selectedSetNames = selectionList.CheckedItems.Cast<string>().ToList();

                    if (!selectedSetNames.Any())
                    {
                        MessageBox.Show("Veuillez cocher au moins un jeu de sélection.", "Aucun jeu sélectionné");
                        return;
                    }

                    string requestType = typeOfRequestCombo.SelectedIndex == 0 ? "intersection" : "union";

                    Services.SelectionSearchService.SearchFromSets(selectedSetNames, requestType);

                    var selectionItems = Services.SelectionDataStore.GetSelectedItems();
                    Autodesk.Navisworks.Api.Application.ActiveDocument.CurrentSelection.CopyFrom(selectionItems);

                    if(hideSelectionCb.Checked)
                    {
                        //ShowOnlySelectedItems();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erreur lors de la recherche");
                }
            };


            getAllButton = new Button() { Text = "Tout récupérer", Dock = DockStyle.None  };
            getAllButton.AutoSize = true;
            getAllButton.Click += (s, e) =>
            {
                try
                {
                    List<ModelItem> allItems;

                    if (requestScopeCombo.SelectedIndex == 0)
                    {
                        allItems = NavisworksUtils.GetAllModelItems();
                    }
                    else
                    {
                        allItems = Autodesk.Navisworks.Api.Application.ActiveDocument.CurrentSelection.SelectedItems.ToList();
                    }

                    if (hideSelectionCb.Checked)
                    {
                        var allModelItems = Autodesk.Navisworks.Api.Application.ActiveDocument.Models.RootItems
                            .SelectMany(root => root.DescendantsAndSelf)
                            .ToList();

                        var toHide = allModelItems.Except(allItems).ToList();

                        Autodesk.Navisworks.Api.Application.ActiveDocument.Models.SetHidden(toHide, true);
                        Autodesk.Navisworks.Api.Application.ActiveDocument.Models.SetHidden(allItems, false);
                    }

                    Services.SelectionDataStore.SetSelection(allItems, new List<string> { "Tout" });

                    ModelItemCollection navisCollection = new ModelItemCollection();
                    navisCollection.AddRange(allItems);
                    Autodesk.Navisworks.Api.Application.ActiveDocument.CurrentSelection.CopyFrom(navisCollection);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la récupération des objets :\n" + ex.Message);
                }

            };

            selectionList = new CheckedListBox();
            selectionList.Dock = DockStyle.Fill;
            selectionList.ScrollAlwaysVisible = true;
            selectionList.CheckOnClick = true;
            
            hideSelectionCb = new CheckBox();
            hideSelectionCb.Text = "Masquer la sélection";
            hideSelectionCb.AutoSize = true;
            hideSelectionCb.Checked = true;

            typeOfRequestCombo = new ComboBox();
            typeOfRequestCombo.Dock = DockStyle.Top;
            typeOfRequestCombo.DropDownStyle = ComboBoxStyle.DropDownList;

            typeOfRequestCombo.Items.AddRange(new object[]
            {
                "Intersection (ie. ET)",
                "Union (ie. OU)"
            });

            typeOfRequestCombo.SelectedIndex = 0;

            requestScopeCombo = new ComboBox();
            requestScopeCombo.Dock = DockStyle.Top;
            requestScopeCombo.DropDownStyle = ComboBoxStyle.DropDownList;

            requestScopeCombo.Items.AddRange(new object[]
            {
                "Tout le document",
                "Sélection courrante" 
            });

            requestScopeCombo.SelectedIndex = 0;

            toolTip.SetToolTip(deleteButton, "Supprime tous les jeux de recherche sélectionnés dans la liste.");
            toolTip.SetToolTip(refreshButton, "Rafraichis la liste des jeux de sélection en les réimportant.");
            toolTip.SetToolTip(typeOfRequestCombo, "Permet de choisir un mode de recherche (si plusieurs jeux choisis).\n" +
                "Intersection: le résultat convient aux règles de tous les jeux.\n" +
                "Union: le résultat convient aux règles d'au moins un des jeux.");
            toolTip.SetToolTip(requestScopeCombo, "Permet de choisir la cible de la requête.");
            toolTip.SetToolTip(hideSelectionCb, "Si coché, masque sur Navisworks tous les éléments ne faisant pas parti du résultat de recherche.");
            toolTip.SetToolTip(searchButton, "Lance la ou les recherches cochées.\nOu le jeu de recherche sélectionné si aucun n'est coché.");
            toolTip.SetToolTip(getAllButton, "Récupère tous les objets.\nSi la cible est la sélection actuelle, récupère la cible.");
        }

        private Panel CreateLeftButtonsPanel()
        {
            var buttonsLayout = new TableLayoutPanel();

            buttonsLayout.RowCount = 2;
            buttonsLayout.ColumnCount = 1;
            buttonsLayout.AutoSize = true;
            buttonsLayout.Dock = DockStyle.None;
            buttonsLayout.Anchor = AnchorStyles.None;

            buttonsLayout.Controls.Add(deleteButton, 0, 0);
            buttonsLayout.Controls.Add(refreshButton, 0, 1);

            Panel centerPanel = new Panel();
            centerPanel.Dock = DockStyle.Fill;
            centerPanel.Controls.Add(buttonsLayout);

            return centerPanel;
        }

        private TableLayoutPanel CreateSetsListPanel()
        {
            TableLayoutPanel selectionLayout = new TableLayoutPanel();

            selectionLayout.RowCount = 2;
            selectionLayout.ColumnCount = 1;
            selectionLayout.Dock = DockStyle.Fill;
            selectionLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            selectionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label selectionLabel = new Label();
            selectionLabel.Text = "Chercher un jeu de sélection";
            selectionLabel.Dock = DockStyle.Top;
            selectionLabel.TextAlign = ContentAlignment.MiddleLeft;
            selectionLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            selectionLabel.Margin = new Padding(0, 0, 0, 10);
            selectionLabel.AutoSize = true;

            selectionLayout.Controls.Add(selectionLabel, 0, 0);
            selectionLayout.Controls.Add(selectionList, 0, 1);

            return selectionLayout;
        }

        private TableLayoutPanel CreateRightActionsPanel()
        {
            TableLayoutPanel RightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4
            };

            RightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            RightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            RightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            RightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));


            TableLayoutPanel TypeOfRequestPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            TypeOfRequestPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            TypeOfRequestPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TypeOfRequestPanel.AutoSize = true;

            Label typeOfRequestLabel = new Label();
            typeOfRequestLabel.Text = "Type de multirequête";
            typeOfRequestLabel.AutoSize = true;
            typeOfRequestLabel.Dock = DockStyle.Top;
            typeOfRequestLabel.TextAlign = ContentAlignment.MiddleLeft;

            TypeOfRequestPanel.Controls.Add(typeOfRequestLabel, 0, 0);
            TypeOfRequestPanel.Controls.Add(typeOfRequestCombo, 0, 1);

            TableLayoutPanel TargetRequestPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            TargetRequestPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            TargetRequestPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TargetRequestPanel.AutoSize = true;

            Label requestScopeLabel = new Label();
            requestScopeLabel.Text = "Cible de la requête";
            requestScopeLabel.AutoSize = true;
            requestScopeLabel.Dock = DockStyle.Top;
            requestScopeLabel.TextAlign = ContentAlignment.MiddleLeft;

            TargetRequestPanel.Controls.Add(requestScopeLabel, 0, 0);
            TargetRequestPanel.Controls.Add(requestScopeCombo, 0, 1);

            TableLayoutPanel BottomActionsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2
            };

            BottomActionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            BottomActionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            BottomActionsPanel.Controls.Add(searchButton, 0, 0);
            BottomActionsPanel.Controls.Add(getAllButton, 1, 0);

            hideSelectionCb.Padding = new Padding(15, 15, 0, 0);
            RightPanel.Controls.Add(hideSelectionCb, 0, 0);
            RightPanel.Controls.Add(TypeOfRequestPanel, 0, 1);
            RightPanel.Controls.Add(TargetRequestPanel, 0, 2);
            RightPanel.Controls.Add(BottomActionsPanel, 0, 3);

            return RightPanel;
        }

        public SelectionPanel()
        {
            try
            {
                InitializeInnerComponents();
                LoadSelectionSets();

                this.Dock = DockStyle.Fill;

                var mainLayout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 3
                };

                mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
                mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));

                var buttonsLayout = CreateLeftButtonsPanel();

                mainLayout.Controls.Add(buttonsLayout, 0, 0);

                var selectionLayout = CreateSetsListPanel();

                mainLayout.Controls.Add(selectionLayout, 1, 0);

                var actionsLayout = CreateRightActionsPanel();

                mainLayout.Controls.Add(actionsLayout, 2, 0);

                mainLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.InsetDouble;

                this.Controls.Add(mainLayout);
            }
            catch (Exception ex) {
                MessageBox.Show(ex.ToString(), "Erreur à l'initialisation");
            }
        }
    }
}
