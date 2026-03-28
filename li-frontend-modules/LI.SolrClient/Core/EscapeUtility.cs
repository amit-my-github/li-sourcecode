using System;
using System.Text.RegularExpressions;

namespace LI.SolrClient.Core
{
    /// <summary>
    /// Escape utility class
    /// </summary>
    public static class EscapeUtility
    {
        #region Member variables

        /// <summary>
        /// All characters regex
        /// </summary>
        private static readonly Regex AllCharactersRegex = new Regex("(\\+|\\&\\&|\\|\\||\\!|\\(|\\)|\\{|\\}|\\[|\\]|\\^|\\\"|\\~|\\*|\\?|\\:|\\\\|\\-|\\/)", RegexOptions.Compiled, TimeSpan.FromSeconds(60));

        /// <summary>
        /// All characters without minus regex
        /// </summary>
        private static readonly Regex AllCharactersWithoutMinusRegex = new Regex("(\\+|\\&\\&|\\|\\||\\!|\\(|\\)|\\{|\\}|\\[|\\]|\\^|\\\"|\\~|\\*|\\?|\\:|\\\\|\\/)", RegexOptions.Compiled, TimeSpan.FromSeconds(60));

        /// <summary>
        /// The boolean query regex
        /// </summary>
        private static readonly Regex BooleanQueryRegex = new Regex("(\\+|\\&\\&|\\|\\||\\!|\\{|\\}|\\[|\\]|\\^|\\~|\\:|\\\\|\\-|\\/)", RegexOptions.Compiled, TimeSpan.FromSeconds(60));
        
        /// <summary>
        /// The boolean query with space regex
        /// </summary>
        private static readonly Regex BooleanQueryWithSpaceRegex = new Regex("(\\+|\\&\\&|\\|\\||\\!|\\{|\\}|\\[|\\]|\\^|\\~|\\:|\\\\|\\-|\\ |\\/)", RegexOptions.Compiled, TimeSpan.FromSeconds(60));

        /// <summary>
        /// All characters with space regex
        /// </summary>
        private static readonly Regex AllCharactersWithSpaceRegex = new Regex("(\\+|\\&\\&|\\|\\||\\!|\\(|\\)|\\{|\\}|\\[|\\]|\\^|\\\"|\\~|\\*|\\?|\\:|\\\\|\\-|\\ |\\/)", RegexOptions.Compiled, TimeSpan.FromSeconds(60));

        #endregion

        #region Methods

        /// <summary>
        /// Escapes the special characters.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="escapeType">Type of the escape.</param>
        /// <returns>
        /// Returns string with escaped special characters
        /// </returns>
        public static string EscapeSpecialCharacters(string value, SpecialCharacterEscapeType escapeType)
        {
            //Ref: http://lucene.apache.org/java/3_1_0/queryparsersyntax.html#Escaping%20Special%20Characters
            if (!string.IsNullOrWhiteSpace(value))
            {
                switch (escapeType)
                {
                    case SpecialCharacterEscapeType.AllCharacters:
                        value = AllCharactersRegex.Replace(value, "\\$1");
                        break;
                    case SpecialCharacterEscapeType.AllCharactersWithoutMinus:
                        value = AllCharactersWithoutMinusRegex.Replace(value, "\\$1");
                        break;
                    case SpecialCharacterEscapeType.BooleanQuery:
                        value = BooleanQueryRegex.Replace(value, "\\$1");
                        break;
                    case SpecialCharacterEscapeType.BooleanQueryWithSpace:
                        value = BooleanQueryWithSpaceRegex.Replace(value, "\\$1");
                        break;
                    case SpecialCharacterEscapeType.AllCharactersWithSpace:
                        value = AllCharactersWithSpaceRegex.Replace(value, "\\$1");
                        break;
                }
            }
            return value;
        }

        #endregion
    }
}
