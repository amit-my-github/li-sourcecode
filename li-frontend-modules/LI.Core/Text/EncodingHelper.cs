using System;
using System.Text;

namespace LI.Core.Text
{
    /// <summary>
    /// Encoding helper class.
    /// </summary>
    public static class EncodingHelper
    {
        #region Methods

        /// <summary>
        /// Gets the encoding.
        /// </summary>
        /// <param name="characterSet">The character set.</param>
        /// <param name="defaultEncoding">The default encoding.</param>
        /// <returns>
        ///     Returns Encoding
        /// </returns>
        public static Encoding GetEncoding(string characterSet, Encoding defaultEncoding)
        {
            var encoding = defaultEncoding;
            if (!string.IsNullOrWhiteSpace(characterSet) && IsValidEncoding(characterSet))
            {
                encoding = Encoding.GetEncoding(characterSet);
            }
            return encoding;
        }

        /// <summary>
        /// Gets the name of the encoding character set web.
        /// </summary>
        /// <param name="characterSet">The character set.</param>
        /// <returns>
        /// Returns character set web name
        /// </returns>
        public static string GetEncodingCharSetWebName(string characterSet)
        {
          return !string.IsNullOrWhiteSpace(characterSet) && IsValidEncoding(characterSet) ? Encoding.GetEncoding(characterSet).WebName : Encoding.UTF8.WebName;
        }

        /// <summary>
        /// Determines whether is valid encoding the specified character set.
        /// </summary>
        /// <param name="characterSet">The character set.</param>
        /// <returns>
        ///     <c>true</c> if is valid encoding the specified name; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidEncoding(string characterSet)
        {
            return !string.IsNullOrWhiteSpace(characterSet) && Array.Exists(Encoding.GetEncodings(), enc => string.Equals(enc.Name, characterSet, StringComparison.OrdinalIgnoreCase));
        }

        #endregion
    }
}
