using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DossierNoteUrlFixer
{
    /// <summary>
    /// Common class
    /// </summary>
    public class CommonFunctions
    {
        #region Methods

        /// <summary>
        /// Removes the HTML.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns plain text without html
        /// </returns>
        public static string RemoveHtml(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var regex = new Regex("<[^>]*>");
                var regexStyle = new Regex("<style[^>]*>[\\s\\S]*?</style>");
                var regexBr = new Regex("<br>");
                value = regexBr.Replace(value, " ");
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = regexStyle.Replace(value, string.Empty);
                }
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = regex.Replace(value, string.Empty);
                }
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("&quote;", "\"");
                }
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("&nbsp;", " ");
                }
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace(Environment.NewLine, " ");
                    value = value.Replace("\n", " ");
                    value = value.Replace("\r", " ");
                }
            }
            return value;
        }

        /// <summary>
        /// Gets the access code.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isPublic">if set to <c>true</c> [is public].</param>
        /// <returns>
        /// Returns access code
        /// </returns>
        public static string GetAccessCode(long dossierId, int userId, bool isPublic)
        {
            const string template = "DOSSIER_NOTE_{0}_{1}";
            return string.Format(template, dossierId, isPublic ? "PUBLIC" : userId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Gets the URL.
        /// </summary>
        /// <param name="uuId">The uu identifier.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        public static string GetUrl(string uuId)
        {
            return string.Format(Configuration.ApplicationSetting.DossierNoteUrlFormat, uuId);
        }

        #endregion

    }
}
