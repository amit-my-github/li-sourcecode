using LI.Core.Common.RegularExpressions;
using System;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.Core.Search
{
    /// <summary>
    /// Search text formatter class
    /// </summary>
    public static class SearchTextFormatter
    {
        #region Methods

        /// <summary>
        /// Replace special characters
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns text of replaced characters
        /// </returns>
        public static string ReplaceSpecialCharacters(string text)
        {
            //This function is used to encode the characters which are not identified as simple English characters
            //like Dutch characters these characters are called as extended ASCII characters
            //Initially we can do this for well known characters like
            //ASCII value = character
            //147= “
            //148= ”
            //151= —
            byte[] bytes = { 147, 148, 151 };
            var encoding = Encoding.GetEncoding(1252); //1252 encoding refers to the encoding of Latin characters
            var correctedText = text;
            if (!string.IsNullOrWhiteSpace(correctedText))
            {
                for (var i = 0; i < bytes.Length; i++)
                {
                    var ch = encoding.GetString(bytes, i, 1);
                    if (!correctedText.Contains(ch)) continue;
                    if (bytes[i] == 147 || bytes[i] == 148)
                    {
                        correctedText = correctedText.Replace(ch, "\"");
                    }
                    else if (bytes[i] == 151)
                    {
                        correctedText = correctedText.Replace(ch, "-");
                    }
                }
            }
            return correctedText;
        }
        
        /// <summary>
        /// Removes the multiple space with single space.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns cleaned text
        /// </returns>
        public static string RemoveMultipleSpaces(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var lookupRegex = new Regex(TextAnalysisRegex.MultipleSpaces, RegexOptions.None, TimeSpan.FromSeconds(60));
            return lookupRegex.Replace(text, " ");
        }

        /// <summary>
        /// Removes the special characters from word boundary.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns cleaned text
        /// </returns>
        public static string RemoveSpecialCharactersFromWordBoundary(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var allSpecialCharactersRegex = new Regex(TextAnalysisRegex.AllSpecialCharacters, RegexOptions.None, TimeSpan.FromSeconds(60));
            var specialCharacterAtBoundaryRegex = new Regex(TextAnalysisRegex.SpecialCharacterAtBoundary, RegexOptions.None, TimeSpan.FromSeconds(60));
            var refinedText = new StringBuilder();
            var words = text.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
            foreach (var word in words) {
                if (allSpecialCharactersRegex.IsMatch(word)) continue;
                if (refinedText.Length > 0)
                {
                    refinedText.Append(" ");
                }
                refinedText.Append(specialCharacterAtBoundaryRegex.Replace(word, string.Empty));
            }
            return RemoveMultipleSpaces(refinedText.ToString()).Trim();
        }

        /// <summary>
        /// Removes the special character word.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>Returns cleaned text</returns>
        public static string RemoveSpecialCharacterWord(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var allSpecialCharactersRegex = new Regex(TextAnalysisRegex.AllSpecialCharacters, RegexOptions.None, TimeSpan.FromSeconds(60));
            var refinedText = new StringBuilder();
            var words = text.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
            foreach (var word in words)
            {
                if (allSpecialCharactersRegex.IsMatch(word)) continue;
                if (refinedText.Length > 0)
                {
                    refinedText.Append(" ");
                }
                refinedText.Append(word);
            }
            return RemoveMultipleSpaces(refinedText.ToString()).Trim();
        }

        #endregion
    }
}
