using LI.Configuration.ApplicationServer.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LI.Configuration.ApplicationServer
{
    /// <summary>
    /// Common class
    /// </summary>
    public static class CommonFunctions
    {
        #region Member variables

        /// <summary>
        /// Website folder prefix
        /// </summary>
        public const string WebsiteFolderPrefix = "WEBSITE_";

        /// <summary>
        /// Place holder regex
        /// </summary>
        private static readonly Regex PlaceholderRegex = new Regex(PlaceholderFormat.PlaceholderRegex, RegexOptions.Compiled | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));

        /// <summary>
        /// Regex for place holder start bracket escape match
        /// </summary>
        private static readonly Regex PlaceholderStartBracketEscapeRegex = new Regex(PlaceholderFormat.PlaceholderStartBracketEscapeRegex, RegexOptions.Compiled | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));

        /// <summary>
        /// Regex for place holder end bracket escape match
        /// </summary>
        private static readonly Regex PlaceholderEndBracketEscapeRegex = new Regex(PlaceholderFormat.PlaceholderEndBracketEscapeRegex, RegexOptions.Compiled | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));

        #endregion

        #region Methods

        /// <summary>
        /// Gets the name of the web site directory.
        /// </summary>
        /// <param name="websiteCode">The website code.</param>
        /// <returns>Return name of the web site directory</returns>
        public static string GetWebsiteDirectoryName(string websiteCode)
        {
            return WebsiteFolderPrefix + websiteCode;
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value">The value.</param>
        /// <param name="defaultValue">The default value.</param><returns>
        /// Returns value
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public static T GetValue<T>(object value, T defaultValue)
        {
            switch (Type.GetTypeCode(typeof(T)))
            {
                case TypeCode.Boolean:
                    {
                        object booleanValue;
                        if (string.Equals(value.ToString().Trim(), "true", StringComparison.OrdinalIgnoreCase) || string.Equals(value.ToString().Trim(), "1", StringComparison.OrdinalIgnoreCase) || string.Equals(value.ToString().Trim(), "yes", StringComparison.OrdinalIgnoreCase))
                        {
                            booleanValue = true;
                        }
                        else
                        {
                            booleanValue = false;
                        }
                        return (T)booleanValue;
                    }

                case TypeCode.String:
                    {
                        return (T)value;
                    }

                default:
                    {
                        if (defaultValue != null)
                        {
                            if (value == null)
                            {
                                return defaultValue;
                            }
                            if (string.IsNullOrWhiteSpace(value.ToString()))
                            {
                                return defaultValue;
                            }
                            return (T)Convert.ChangeType(value, typeof(T), CultureInfo.CurrentCulture);
                        }
                        return (T)value;
                    }
            }
        }

        /// <summary>
        /// Replaces the placeholder.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="placeholders">The place holders.</param>
        /// <param name="basePlaceholders">The base placeholders.</param><returns>
        /// Returns placeholder
        /// </returns>
        public static string ReplacePlaceholder(string value, Dictionary<string, string> placeholders, Dictionary<string, string> basePlaceholders)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                //Replace escaped bracket with temp string
                ReplaceEscapedBrackets(ref value);
                if (placeholders?.Count > 0 || basePlaceholders?.Count > 0)
                {
                    //Find placeholder
                    var mts = PlaceholderRegex.Matches(value);
                    if (mts.Count > 0)
                    {
                        foreach (Match mt in mts)
                        {
                            if (!string.IsNullOrWhiteSpace(mt?.Value) && mt.Groups.Count > 1)
                            {
                                var pName = mt.Groups[1].Value.Trim();
                                // Give prio to folder's placehoder file first then main placeholder file
                                if (placeholders != null && placeholders.ContainsKey(pName))
                                {
                                    value = Regex.Replace(value, Regex.Escape(mt.Value), placeholders[pName], RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                                }
                                else if (basePlaceholders != null && basePlaceholders.ContainsKey(pName))
                                {
                                    value = Regex.Replace(value, Regex.Escape(mt.Value), basePlaceholders[pName], RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                                }
                            }
                        }
                    }
                }

                //Undo replace of escaped bracket
                UndoReplaceEscapedBrackets(ref value);
            }
            return value;
        }

        /// <summary>
        /// Replaces the escaped brackets.
        /// </summary>
        /// <param name="value">The value.</param>
        private static void ReplaceEscapedBrackets(ref string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                if (PlaceholderStartBracketEscapeRegex.IsMatch(value))
                {
                    value = PlaceholderStartBracketEscapeRegex.Replace(value, PlaceholderFormat.PlaceholderStartBracketReplaceString);
                }
                if (PlaceholderEndBracketEscapeRegex.IsMatch(value))
                {
                    value = PlaceholderEndBracketEscapeRegex.Replace(value, PlaceholderFormat.PlaceholderEndBracketReplaceString);
                }
            }
        }

        /// <summary>
        /// Undoes the replace escaped brackets.
        /// </summary>
        /// <param name="value">The value.</param>
        private static void UndoReplaceEscapedBrackets(ref string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                if (Regex.IsMatch(value, PlaceholderFormat.PlaceholderStartBracketReplaceString, RegexOptions.None, TimeSpan.FromSeconds(60)))
                {
                    value = Regex.Replace(value, PlaceholderFormat.PlaceholderStartBracketReplaceString, PlaceholderFormat.PlaceholderStartBracket, RegexOptions.None, TimeSpan.FromSeconds(60));
                }
                if (Regex.IsMatch(value, PlaceholderFormat.PlaceholderEndBracketReplaceString, RegexOptions.None, TimeSpan.FromSeconds(60)))
                {
                    value = Regex.Replace(value, PlaceholderFormat.PlaceholderEndBracketReplaceString, PlaceholderFormat.PlaceholderEndBracket, RegexOptions.None, TimeSpan.FromSeconds(60));
                }
            }
        }

        #endregion
    }
}


