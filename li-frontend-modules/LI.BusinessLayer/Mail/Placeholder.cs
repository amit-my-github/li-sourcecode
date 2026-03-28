using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Placeholder class
    /// </summary>
    public class Placeholder : BusinessBase
    {
        #region Member variables

        /// <summary>
        /// The place holder regex
        /// </summary>
        private const string PlaceHolderRegex = @"(?<placeholder>{\$(?<name>[^{}]+)})";

        #endregion

        #region Methods

        /// <summary>
        /// Replaces the placeholder by value.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="variablePlaceholder">The variable placeholder.</param>
        /// <param name="fixedPlaceholder">The fixed placeholder.</param>
        /// <param name="globalPlaceholder">The global placeholder.</param>
        public static string ReplacePlaceholderByValue(string text, Dictionary<string, string> variablePlaceholder, ICollection<Data.Entity.DTO.EmailPlaceholderDTO> fixedPlaceholder, Dictionary<string, string> globalPlaceholder)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                var placeholders = ExtractPlaceholder(text);
                if ((placeholders != null) && placeholders.Count > 0)
                {
                    foreach (var itm in placeholders)
                    {
                        var keyName = itm.Value.Trim();
                        if ((variablePlaceholder != null) && variablePlaceholder.Count > 0)
                        {
                            var res = (from a in variablePlaceholder where a.Key.ToLower(CultureInfo.CurrentCulture) == keyName.ToLower(CultureInfo.CurrentCulture) select a).FirstOrDefault();
                            if (res.Key != null)
                            {
                                text = text.Replace(itm.Key.Trim(), res.Value);
                                continue;
                            }
                        }
                        if ((fixedPlaceholder != null) && fixedPlaceholder.Count > 0)
                        {
                            var finalFixedPlaceholder = (from fph in fixedPlaceholder where fph.Name.Trim().ToLower(CultureInfo.CurrentCulture) == keyName.Trim().ToLower(CultureInfo.CurrentCulture) select fph.Value).FirstOrDefault();
                            if ((finalFixedPlaceholder != null))
                            {
                                text = text.Replace(itm.Key.Trim(), finalFixedPlaceholder);
                                continue;
                            }
                        }
                        if ((globalPlaceholder != null) && globalPlaceholder.Count > 0)
                        {
                            var res = (from a in globalPlaceholder where a.Key.ToLower(CultureInfo.CurrentCulture) == keyName.ToLower(CultureInfo.CurrentCulture) select a).FirstOrDefault();
                            if (res.Key != null)
                            {
                                text = text.Replace(itm.Key.Trim(), res.Value);
                            }
                        }
                    }
                }
            }
            return text;
        }

        /// <summary>
        /// Extracts the placeholder.
        /// </summary>
        /// <param name="templateText">The template text.</param>
        /// <returns>
        /// Returns list of placeholder from template
        /// </returns>
        public static Dictionary<string, string> ExtractPlaceholder(string templateText)
        {
            var placeholders = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(templateText))
            {
                var matches = Regex.Matches(templateText, PlaceHolderRegex, RegexOptions.Compiled | RegexOptions.Multiline | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                if (matches.Count > 0)
                {
                    foreach (Match item in matches)
                    {
                        var placeholder = item.Groups["placeholder"];
                        var name = item.Groups["name"];
                        if ((placeholder != null) && !string.IsNullOrWhiteSpace(placeholder.Value) && (name != null) && !string.IsNullOrWhiteSpace(name.Value) && !placeholders.ContainsKey(placeholder.Value.Trim()))
                        {
                            placeholders.Add(placeholder.Value.Trim(), name.Value.Trim());
                        }
                    }
                }
            }
            return placeholders;
        }

        #endregion

    }
}