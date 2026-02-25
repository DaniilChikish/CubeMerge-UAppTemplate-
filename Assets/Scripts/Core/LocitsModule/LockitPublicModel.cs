using UApp.Core.DataModels.Public;
using UApp.Core.Locits.Scheme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace UApp.Core.Locits
{
    /// <summary>
    /// Загружает локали по списку из MainConfig
    /// Считывает словарь для каждого языка из отдельного файла.
    /// При отсутствии бинарного файла со словарем для конкретного языка в PersistentData, читает его из StreamingAssets и записывает в PersistentData.
    /// Обновляет и перезаписывает словари, когда они передаются от GameDataProvider внутри GameDataStruct. 
    /// </summary>
    public class LockitPublicModel : BasePublicModel<LockitPublicScheme>
    {
        public readonly string LanguageCode;
        public override string DataName => LanguageCode;
        public override string Folder => "LocalesData/";

        private readonly Dictionary<char, string> _invalidChar = new Dictionary<char, string>
        {
            {'…', "..."},
            {'’', "'"},
            {'`', "'"},
            {'–', "-"},
            {'─', "-"}
        };

        public LockitPublicModel(string langCode)
        {
            LanguageCode = langCode;
        }

        public string Translate(string localeKey, string[] p)
        {
            if (string.IsNullOrEmpty(localeKey) || Content == null)
                return string.Empty;

            if (!Content.ContainsKey(localeKey))
            {
                return $"Locale [{localeKey}] not found!";
            }

            //var resultText = Content[localeKey]; 
            var resultText = Content.FirstOrDefault(x => x.Key.Equals(localeKey, StringComparison.OrdinalIgnoreCase)).Value; 

            if (string.IsNullOrEmpty(resultText))
                return $"Locale [{localeKey}] empty!";

            if (p != null && p.Length > 0)
            {
                resultText = String.Format(resultText, p);
            }

            resultText = resultText.Trim(' ');
            return ReplaceVars(resultText);
        }

        public List<string> CutTextFromTo(string text, string ptrn)
        {
            var pattern = new Regex(@"(?<=<" + ptrn + @">)[\s\S]+?(?=<\/" + ptrn + ">)", RegexOptions.Singleline);
            var result = pattern.Matches(text);

            var list = new List<string>();
            foreach (Group res in result)
            {
                list.Add(res.ToString());
            }

            return list;
        }

        private string ReplaceVars(string text)
        {
            FixChar(ref text);

            //todo если необходимо сделать эту штуку с биндом имен персонажей. нужно переделать так как пропал BindProcessor
            /*var keys = Regex.Matches(text, @"{{(\w+)}}").Cast<Match>().Select(x => x.Groups[1].Value.ToString())
                .ToList();

            if (keys.Count > 0)
            {
                foreach (var key in keys)
                    if (_bindProcessor.Context.ContainsKey(key))
                    {
                        text = text.Replace("{{" + key + "}}", _bindProcessor.Context[key].ToString());
                    }
            }*/

            if (text.Contains("<<") && text.Contains(">>"))
                text = text.Replace("<<", "<color=#2c7d00>").Replace(">>", "</color>");

            if (text.Contains("<*") && text.Contains("*>"))
                text = text.Replace("<*", "<color=#4658AB>").Replace("*>", "</color><font=\"VERDANA SDF\">");

            if (text.Contains("[") && text.Contains("]:"))
                text = text.Replace("[", "<color=#594F82>[").Replace("]:", "]:</color>");

            return text;
        }

        /// <summary>
        /// Заменяем символы которых нет в шрифте на те которые есть в шрифте
        /// </summary>
        /// <param name="text">Текст над которым производится замена</param>
        private void FixChar(ref string text)
        {
            if (!_invalidChar.Keys.Any(text.Contains))
                return;
            foreach (var c in _invalidChar)
            {
                text = text.Replace(c.Key.ToString(), c.Value);
            }
        }

        public List<string> FindKeys(string substring)
        {
            return Content.Keys.Where(x => x.Contains(substring)).ToList();
        }


    }
}