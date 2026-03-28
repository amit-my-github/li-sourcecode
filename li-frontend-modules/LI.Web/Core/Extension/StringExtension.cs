using LI.Core.Common.Constants;
using System;

namespace LI.Web.Core.Extension
{
    /// <summary>
    /// Extension methods for String.
    /// </summary>
    public static class StringExtension
    {

        /// <summary>
        /// Determines whether [is equal without case] [the specified source].
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <returns>Return true if equal otherwise false</returns>
        public static bool IsEqualWithoutCase(this string source, string destination)
        {
            source = source?.Trim();
            destination = destination?.Trim();
            return string.Equals(source, destination, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the index without case check.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <returns>Reports the zero-based index of the first occurrence of the specified string in the current System.String object.</returns>
        public static int GetIndexWithoutCase(this string source, string destination)
        {
            return source.Trim().IndexOf(destination.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the display text.
        /// </summary>
        /// <param name="textValue">The text value.</param>
        /// <param name="maxCharLength">Maximum length of the character.</param>
        /// <param name="shouldTruncateMiddle">if set to <c>true</c> [should truncate middle].</param>
        /// <param name="increaseCharMaxLength">Maximum length of the increase character.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string GetDisplayText(this string textValue, int maxCharLength, bool shouldTruncateMiddle, int increaseCharMaxLength)
        {
            if (!string.IsNullOrWhiteSpace(textValue))
            {
                if (shouldTruncateMiddle)
                {
                    increaseCharMaxLength += 2; //2 - due to 1-1 space around [...] if middle truncation is ON
                }
                var calculatedLength = textValue.Trim().Length - maxCharLength;
                if (calculatedLength > increaseCharMaxLength)
                {
                    if (shouldTruncateMiddle)
                    {
                        textValue = textValue.Trim();
                        var leftCharsLen = Math.Ceiling(Convert.ToDouble(maxCharLength / 2));
                        var rightCharsLen = Math.Floor(Convert.ToDouble(maxCharLength / 2));
                        var leftString = textValue.Substring(0, Convert.ToInt32(leftCharsLen));
                        var rightString = textValue.Substring(textValue.Length - Convert.ToInt32(rightCharsLen), Convert.ToInt32(rightCharsLen));
                        textValue = leftString + " " + TextSymbol.MoreDots + " " + rightString;
                    }
                    else
                    {
                        textValue = textValue.Trim().Substring(0, maxCharLength) + TextSymbol.MoreDots;
                    }
                }
            }
            return textValue;
        }

        /// <summary>
        /// Javas the script escape single quote.
        /// </summary>
        /// <param name="textValue">The text value.</param>
        /// <returns>Returns escaped single quote string</returns>
        public static string JavaScriptEscapeSingleQuote(this string textValue)
        {
            return !string.IsNullOrWhiteSpace(textValue) ? textValue.Replace(@"\", @"\\").Replace("'", "\\'") : textValue;
        }

        /// <summary>
        /// Javas the script escape double quote.
        /// </summary>
        /// <param name="textValue">The text value.</param>
        /// <returns>Returns escaped double quote string. </returns>
        public static string JavaScriptEscapeDoubleQuote(this string textValue)
        {
            return !string.IsNullOrWhiteSpace(textValue) ? textValue.Replace(@"\", @"\\").Replace("\"", "\\\"") : textValue;
        }

        /// <summary>
        /// Javas the script replace new line.
        /// </summary>
        /// <param name="textValue">The text value.</param>
        /// <returns>
        /// Returns string of removed new line 
        /// </returns>
        public static string JavaScriptReplaceNewLine(this string textValue)
        {
            return !string.IsNullOrWhiteSpace(textValue) ? textValue.Replace("\n", " ") : textValue;
        }
    }
}
