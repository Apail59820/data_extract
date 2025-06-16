using Autodesk.Navisworks.Api;
using System.Collections.Generic;
using System.Linq;

namespace DataExtract.Services
{
    public static class SelectionSearchService
    {
        public static void SearchFromSets(List<string> setNames, string requestType)
        {
            var document = Application.ActiveDocument;
            var setsRoot = document.SelectionSets.RootItem;

            var matchingSets = setsRoot.Children
                .OfType<SelectionSet>()
                .Where(s => setNames.Contains(s.DisplayName))
                .ToList();

            if (!matchingSets.Any())
                return;

            var setsAsHashSets = matchingSets
                .Select(set => set.GetSelectedItems()?.OfType<ModelItem>().ToHashSet() ?? new HashSet<ModelItem>())
                .ToList();

            HashSet<ModelItem> result;

            if (requestType.Equals("intersection", System.StringComparison.OrdinalIgnoreCase))
            {
                result = new HashSet<ModelItem>(setsAsHashSets.First());
                foreach (var s in setsAsHashSets.Skip(1))
                    result.IntersectWith(s);
            }
            else if (requestType.Equals("union", System.StringComparison.OrdinalIgnoreCase))
            {
                result = new HashSet<ModelItem>();
                foreach (var s in setsAsHashSets)
                    result.UnionWith(s);
            }
            else
            {
                throw new System.ArgumentException("Type de requête inconnu : " + requestType);
            }

            ModelItemCollection collection = new ModelItemCollection();

            foreach (var item in result)
            {
                collection.Add(item);
            }

            Services.SelectionDataStore.SetSelection(collection.ToList(), setNames);
        }
    }
}
