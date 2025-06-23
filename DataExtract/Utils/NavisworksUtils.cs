using Autodesk.Navisworks.Api;
using System.Collections.Generic;

namespace DataExtract.Utils
{
    public static class NavisworksUtils
    {
        public static List<ModelItem> GetAllModelItems()
        {
            var allItems = new List<ModelItem>();

            foreach (var root in Application.ActiveDocument.Models.RootItems)
            {
                TraverseModelItems(root, allItems);
            }

            return allItems;
        }

        private static void TraverseModelItems(ModelItem item, List<ModelItem> collected)
        {
            if (item == null)
            {
                return;
            }

            collected.Add(item);

            foreach(ModelItem child in item.Children)
            {
                TraverseModelItems(child, collected);
            }
        }
    }
}
