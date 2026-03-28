using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;

namespace LI.Core.Extensions
{
    /// <summary>
    /// String extensions class
    /// </summary>
    public static class StringExtensions
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified value is numeric.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns true if numeric; otherwise false.</returns>
        public static bool IsNumeric(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) && double.TryParse(value, out _);
        }

        /// <summary>
        /// Determines whether the specified value is numeric.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns true if numeric; otherwise false.</returns>
        public static bool IsValidForDecimal(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) && decimal.TryParse(value, out _);
        }

        /// <summary>
        /// Converts to decimal.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Nullable
        /// </returns>
        public static decimal? ToDecimal(this string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var isValid = decimal.TryParse(value, NumberStyles.AllowDecimalPoint, Thread.CurrentThread.CurrentUICulture.NumberFormat, out var result);
                if (isValid)
                {
                    return result;
                }
            }
            return null;
        }

        /// <summary>
        /// To the separate string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separate string
        /// </returns>
        public static string ToSeparateString(this string[] value, string separator)
        {
            return value != null && value.Length > 0
                ? string.Join(separator ?? string.Empty, value.Where(v => !string.IsNullOrWhiteSpace(v)).ToArray())
                : string.Empty;
        }

        /// <summary>
        /// To the string list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        public static IList<string> ToList(this string value, string separator)
        {
            return ToList(value, separator, false);
        }

        /// <summary>
        /// To the list.
        /// </summary>
        /// <typeparam name="T">Convert type.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        public static IList<T> ToList<T>(this string value, string separator)
        {
            return ToList<T>(value, separator, false);
        }

        /// <summary>
        /// To the unique list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        public static IList<string> ToUniqueList(this string value, string separator)
        {
            return ToList(value, separator, true);
        }

        /// <summary>
        /// To the unique list.
        /// </summary>
        /// <typeparam name="T">Convert type.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        public static IList<T> ToUniqueList<T>(this string value, string separator)
        {
            return ToList<T>(value, separator, true);
        }

        /// <summary>
        /// Converts a string to an HTML-encoded string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns a encoded string.
        /// </returns>
        public static string ToHtmlEncode(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) ? HtmlEncodeSpecialCharacters(WebUtility.HtmlEncode(value)) : value;
        }

        /// <summary>
        /// Converts a string that has been HTML-encoded for HTTP transmission into a decoded string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns a decoded string.
        /// </returns>
        public static string ToHtmlDecode(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) ? WebUtility.HtmlDecode(value) : value;
        }

        /// <summary>
        /// Convert to the URL encode string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns URL encode string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings", Justification = "Value is not url.")]
        public static string ToUrlEncode(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) ? HttpUtility.UrlEncode(value) : value;
        }

        /// <summary>
        /// Converts to URL encode string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="encoding">The encoding.</param>
        /// <returns>
        /// Returns URL encode string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string ToUrlEncode(this string value, Encoding encoding)
        {
            return !string.IsNullOrWhiteSpace(value) ? HttpUtility.UrlEncode(value, encoding) : value;
        }

        /// <summary>
        /// Convert to the URL decode string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns URL decode string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings", Justification = "Value is not url.")]
        public static string ToUrlDecode(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) ? HttpUtility.UrlDecode(value) : value;
        }

        /// <summary>
        /// Escapes the regex chars.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns string with escaped regex chars.
        /// </returns>
        public static string EscapeRegexChars(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            var escapeChars = new[] { "\\", "*", "+", "?", "|", "[", "(", ")", "^", "$", ".", "#", "]", "-", "{", "}" };
            return escapeChars.Aggregate(value, (current, escapeChar) => current.Replace(escapeChar, "\\" + escapeChar));
        }

        /// <summary>
        /// To the boolean.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Boolean value
        /// </returns>
        public static bool ToBoolean(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) && (string.Equals(value.Trim(), "true", StringComparison.OrdinalIgnoreCase) || string.Equals(value.Trim(), "1", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Convert to safe SQL string. Single quote replaced with double single quote.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns safe SQL string
        /// </returns>
        public static string ToSafeSqlString(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) ? value.Replace("'", "''") : value;
        }

        /// <summary>
        /// Escapes the SQL like Wildcard character.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Escaped value
        /// </returns>
        public static string EscapeSqlLikeWildcardCharacter(this string value)
        {
            //Ref: https://msdn.microsoft.com/en-us/library/ms179859.aspx
            return !string.IsNullOrWhiteSpace(value) ? value.Replace("[", "[[]").Replace("_", "[_]").Replace("%", "[%]") : value;
        }

        /// <summary>
        /// Removes the HTML.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns plain text
        /// </returns>
        public static string RemoveHtml(this string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var htmlTagRegex = new Regex("<[^>]*>", RegexOptions.None, TimeSpan.FromSeconds(60));
                var styleTagRegex = new Regex("<style[^>]*>[\\s\\S]*?</style>", RegexOptions.None, TimeSpan.FromSeconds(60));
                var brTagRegex = new Regex("<br>", RegexOptions.None, TimeSpan.FromSeconds(60));
                var spacesRegex = new Regex("\\s+", RegexOptions.None, TimeSpan.FromSeconds(60));
                value = brTagRegex.Replace(value, " ");
                value = styleTagRegex.Replace(value, "");
                value = htmlTagRegex.Replace(value, "");
                value = value.Replace("\r\n", " ");
                value = value.Replace("\r", " ");
                value = value.Replace("\n", " ");
                value = value.ToHtmlDecode();
                value = spacesRegex.Replace(value, " ").Trim();
            }
            return value;
        }

        /// <summary>
        /// Replaces the new line.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="replaceText">The replace text.</param>
        /// <returns>
        /// Returns string with replaced newline character with a specified text
        /// </returns>
        public static string ReplaceNewLine(this string value, string replaceText)
        {
            return value != null ? value.Replace("\r\n", replaceText).Replace("\r", replaceText).Replace("\n", replaceText) : string.Empty;
        }

        /// <summary>
        /// Removes the new line.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns string after removing newline
        /// </returns>
        public static string RemoveNewLine(this string value)
        {
            return value.ReplaceNewLine(string.Empty);
        }

        /// <summary>
        /// To the string list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <param name="unique">if set to <c>true</c> then unique.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<string> ToList(string value, string separator, bool unique)
        {
            var list = new List<string>();
            if (!string.IsNullOrWhiteSpace(value))
            {
                foreach (var item in value.Trim().Split(separator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!string.IsNullOrWhiteSpace(item) && (!unique || !list.Contains(item.Trim())))
                    {
                        list.Add(item.Trim());
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// To the list.
        /// </summary>
        /// <typeparam name="T">Convert type.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <param name="unique">if set to <c>true</c> then unique.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        /// <exception cref="NotSupportedException">Invalid type</exception>
        private static List<T> ToList<T>(this string value, string separator, bool unique)
        {
            var convertType = Type.GetTypeCode(typeof(T));
            if (!(convertType == TypeCode.Int16 || convertType == TypeCode.Int32 || convertType == TypeCode.Int64 || convertType == TypeCode.Double || convertType == TypeCode.Decimal || convertType == TypeCode.Single))
            {
                throw new NotSupportedException("Invalid type");
            }
            var list = new List<T>();
            if (!string.IsNullOrWhiteSpace(value))
            {
                foreach (var item in value.Trim().Split(separator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries))
                {
                    if (string.IsNullOrWhiteSpace(item)) continue;
                    var convertedValue = Convert<T>(item.Trim());
                    if (!unique || !list.Contains(convertedValue))
                    {
                        list.Add(convertedValue);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Converts the specified value.
        /// </summary>
        /// <typeparam name="T">Convert type.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns>Returns converted value</returns>
        private static T Convert<T>(object value)
        {
            return (T)System.Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Parses the query string.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns collection of query string parameters.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static NameValueCollection ParseQueryString(this string url)
        {
            var uri = new Uri(url);
            return HttpUtility.ParseQueryString(uri.Query);
        }

        /// <summary>
        /// Replaces all occurrences of string values by a specified string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="oldValues">The old values.</param>
        /// <param name="newValue">The new value.</param>
        /// <returns>
        /// Returns a new string in which all occurrences of string values are replaced by a specified string
        /// </returns>
        public static string ReplaceAll(this string value, IEnumerable<string> oldValues, string newValue)
        {
            return string.IsNullOrWhiteSpace(value) || oldValues == null || newValue == null
                ? value
                : oldValues.Aggregate(value, (current, item) => current.Replace(item, newValue));
        }

        /// <summary>
        /// Removes the ASCII control characters.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Return string without ASCIIControl characters</returns>
        // ReSharper disable once InconsistentNaming
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ASCII")]
        // ReSharper disable once InconsistentNaming
        public static string RemoveASCIIControlCharacters(this string value)
        {
            return !string.IsNullOrWhiteSpace(value) ? new string(value.Where(c => !char.IsControl(c)).ToArray()) : string.Empty;
        }

        /// <summary>
        /// Trims the start.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns trimmed string
        /// </returns>
        public static string TrimStart(this string target, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            string result = target.Trim();
            if (result.StartsWith(value, StringComparison.OrdinalIgnoreCase))
            {
                result = result.Substring(value.Length).Trim();
            }
            return result;
        }

        /// <summary>
        /// HTMLs the encode special characters.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string HtmlEncodeSpecialCharacters(string value)
        {
            value = value.Replace("€", "&euro;");
            return value;
        }

        #endregion
    }
}