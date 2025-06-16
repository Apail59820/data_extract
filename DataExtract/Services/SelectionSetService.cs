using Autodesk.Navisworks.Api;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace DataExtract.Services
{
    public static class SelectionSetService
    {
        public static List<string> GetSelectionSetNames()
        {
            var searchSets = Application.ActiveDocument.SelectionSets.RootItem;

            List<string> setNames = new List<string>();

            foreach (SavedItem item in searchSets.Children)
            {
                if (item is SelectionSet selectionSet)
                {
                    setNames.Add(selectionSet.DisplayName);
                }
            }

            return setNames;
        }
    }
}
