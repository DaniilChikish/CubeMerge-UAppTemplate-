using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using System.Linq;

namespace UApp.Editor
{
    public class CSVToJSONLocaleConverter 
    {

        [MenuItem("Assets/UApp/Parse CSV Locale to JSON")]
        private static void HandleMenuElement(MenuCommand menuCommand)
        {

            var prefixes = new Dictionary<string, string>()
            {
                { "English",    "en"},
                { "Ukrainian",  "uk"},
                { "Deutch",     "de"},
                { "Polish",     "pl"},
                { "French",     "fr"},
            };

            for (int i = 0; i < Selection.objects.Length; i++)
            {
                if (Selection.objects[i] is TextAsset file)
                {
                    var locales = new List<string>();
                    var keys = new List<string>();

                    if (ReadRows(file, out var rows))
                    {
                        for (int key_i = 0; key_i < rows.Count; key_i++)
                        {
                            keys.Add(rows[key_i][0]);
                        }
                    }

                    if (ReadColumnNames(file, out var titles))
                    {
                        for (int locale_i = 2; locale_i < 7; locale_i++)
                        {
                            locales.Add(titles[locale_i]);
                        }
                    }

                    foreach (var locale in locales)
                    {
                        var output = "{\n";

                        foreach (var key in keys)
                        {
                            var rawValue = rows[keys.IndexOf(key)][locales.IndexOf(locale) + 2].Trim();
                            var value = rawValue.Length > 0 ? rawValue : "no translate";
                            output += $"\"{key}\" : \"{value}\"";
                            output += key == keys.Last() ? "\n" : ",\n";
                        }

                        output += "}";

                        var path = Path.GetDirectoryName(AssetDatabase.GetAssetPath(file)) + $"/{prefixes[locale]}.json";

                        using FileStream fs = new FileStream(path, FileMode.Create);
                        using StreamWriter writer = new StreamWriter(fs);
                        writer.Write(output);
                    }

                    AssetDatabase.Refresh();
                }
            }

            Debug.Log("CSV Locale to JSON: File processing success!");
        }

        private static bool ReadColumnNames(TextAsset file, out string[] result)
        {
            var splitters = new string[] { "\r\n", "\r", "\n" };
            var lines = file.text.Split(splitters, StringSplitOptions.None);

            if(lines.Length > 0 )
            {
                result = lines[0].Split(',', StringSplitOptions.None);
                return true;
            }

            result = default;
            return false;
        }

        private static bool ReadRows(TextAsset file, out List<string[]> result)
        {
            var splitters = new string[] { "\r\n", "\r", "\n" };
            var lines = file.text.Split(splitters, StringSplitOptions.None);

            if (lines.Length > 1)
            {
                result = new List<string[]>();
                var regex = new Regex(@"(?:^|,)(?:""(?<value>(?:[^""]|"""")*)""|(?<value>[^"",]*))");

                for (var i = 1; i < lines.Length; i++)
                {
                    var line = lines[i];
                    var matches = regex.Matches(line);
                    var row = new List<string>();

                    foreach (Match match in matches)
                    {
                        var value = match.Groups["value"].Value.Replace("\"\"", "\"");
                        row.Add(value);
                    }

                    if (row.Count > 0)
                    {
                        result.Add(row.ToArray());
                    }
                }
                
                return true;
            }

            result = default;
            return false;
        }

    }
}
