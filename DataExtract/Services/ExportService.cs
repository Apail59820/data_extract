using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Navisworks.Api;

namespace DataExtract.Services
{
    public static class ExportService
    {
        public static void ExportSelectionToCsv(string filePath, IEnumerable<ModelItem> items, Dictionary<string, List<string>> template)
        {
            var headers = new List<string>();

            foreach (var category in template)
            {
                foreach (var prop in category.Value)
                {
                    headers.Add($"{category.Key} - {prop}");
                }
            }

            var rows = new List<List<string>>();

            foreach (var item in items)
            {
                var row = new List<string>();

                foreach (var category in template)
                {
                    var cat = item.PropertyCategories.FirstOrDefault(c => c.DisplayName == category.Key);

                    foreach (var propName in category.Value)
                    {
                        string value = "";

                        if (cat != null)
                        {
                            var prop = cat.Properties.FirstOrDefault(p => p.DisplayName == propName);
                            if(prop?.Value.IsDisplayString == true)
                            {
                                value = prop.Value.ToDisplayString();
                            }
                        }

                        row.Add(value);
                    }
                }

                rows.Add(row);
            }

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(";", headers));

            foreach (var row in rows)
            {
                var escaped = row.Select(v =>
                    string.IsNullOrEmpty(v) ? "" : $"\"{v.Replace("\"", "\"\"")}\""
                );
                sb.AppendLine(string.Join(";", escaped));
            };

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
