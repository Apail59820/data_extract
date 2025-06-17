using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DataExtract.Services
{
    public static class TemplateManager
    {
        private static Dictionary<string, List<string>> _currentTemplate;

        public static event EventHandler TemplateChanged;

        public static void LoadDefault()
        {
            _currentTemplate = new Dictionary<string, List<string>>
            {
                { "Elément", new List<string> { "Nom", "Type" } }
            };

            TemplateChanged?.Invoke(null, EventArgs.Empty);
        }
        static TemplateManager()
        {
            LoadDefault();
        }

        public static Dictionary<string, List<string>> GetTemplate()
        {
            var copy = new Dictionary<string, List<string>>();
            foreach (var kvp in _currentTemplate)
            {
                copy[kvp.Key] = new List<string>(kvp.Value);
            }
            return copy;
        }

        public static void SetTemplate(Dictionary<string, List<string>> newTemplate)
        {
            _currentTemplate = new Dictionary<string, List<string>>();
            foreach (var kvp in newTemplate)
                _currentTemplate[kvp.Key] = new List<string>(kvp.Value);

            TemplateChanged.Invoke(null, EventArgs.Empty);
        }

        public static void UpdateTemplate(string category, string property)
        {
            if (!_currentTemplate.ContainsKey(category))
                _currentTemplate[category] = new List<string>();

            if (!_currentTemplate[category].Contains(property))
            {
                _currentTemplate[category].Add(property);
                TemplateChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static void RemoveProperty(string category, string property)
        {
            if ( _currentTemplate.ContainsKey(category))
            {
                _currentTemplate[category].Remove(property);
                if (_currentTemplate[category].Count == 0)
                    _currentTemplate.Remove(category);

                TemplateChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static void SaveToFile(string filePath)
        {
            var json = JsonSerializer.Serialize(_currentTemplate, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Le fichier de template est introuvable.", filePath);

            var json = File.ReadAllText(filePath);
            _currentTemplate = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json)
                ?? new Dictionary<string, List<string>>();

            TemplateChanged?.Invoke(null, EventArgs.Empty);

        }
    }
}
