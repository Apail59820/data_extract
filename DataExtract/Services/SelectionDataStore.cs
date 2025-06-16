using Autodesk.Navisworks.Api;
using System;
using System.Collections.Generic;

namespace DataExtract.Services
{
    public static class SelectionDataStore
    {
        private static readonly List<ModelItem> _selectedItems = new List<ModelItem>();
        private static readonly List<string> _sourceSelectionSets = new List<string>();

        public static event EventHandler SelectionChanged;


        public static void SetSelection(IEnumerable<ModelItem> items, IEnumerable<string> sourceSets)
        {
            _selectedItems.Clear();
            _selectedItems.AddRange(items);

            _sourceSelectionSets.Clear();
            _sourceSelectionSets.AddRange(sourceSets);

            SelectionChanged?.Invoke(null, EventArgs.Empty);
        }

        public static IReadOnlyList<ModelItem> GetSelectedItems() => _selectedItems.AsReadOnly();
        public static IReadOnlyList<string> GetSourceSelectionSetNames() => _sourceSelectionSets.AsReadOnly();

        public static void Clear()
        {
            _selectedItems.Clear();
            _sourceSelectionSets.Clear();
        }

        public static bool HasSelection => _selectedItems.Count > 0;
    }

}
