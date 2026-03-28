using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document utility class
    /// </summary>
    public static class DocumentUtility
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified publisher name is kluwer.
        /// </summary>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <returns>
        /// Returns true if Kluwer; otherwise false.
        /// </returns>
        public static bool IsKluwer(string publisherName)
        {
            return !string.IsNullOrWhiteSpace(publisherName) && PublisherName.GetKluwerPublisherNames().Contains(publisherName.Trim(), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether the specified URL is protected content URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns true if protected content url; otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsProtectedContentUrl(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && (IsLocalContentUrl(url) || IsDigibiebContentUrl(url) || IsCatalogContentUrl(url));
        }

        /// <summary>
        /// Determines whether the specified URL is local content URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        ///   <c>true</c> if the specified URL is local content URL; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsLocalContentUrl(string url)
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                var protectedContentUrlRegex = new Regex(ConfigurationParameter.ProtectedContentUrlPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                var localContentUrlRegex = new Regex(ConfigurationParameter.LocalContentUrlPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                return protectedContentUrlRegex.IsMatch(url) || localContentUrlRegex.IsMatch(url);
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified URL is digibieb content URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        ///   <c>true</c> if the specified URL is digibieb content URL; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsDigibiebContentUrl(string url)
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                var digibiebUrlRegex = new Regex(ConfigurationParameter.DigibiebContentUrlPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                return digibiebUrlRegex.IsMatch(url);
            }
            return false;
        }

        /// <summary>
        /// Determines whether is catalog content URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        ///   <c>true</c> if is catalog content URL otherwise false <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsCatalogContentUrl(string url)
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                var catalogUrlRegex = new Regex(ConfigurationParameter.CatalogContentUrlPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                return catalogUrlRegex.IsMatch(url);
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified URL is website internal URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns true if specified url in website internal url; otherwise false.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsWebsiteInternalUrl(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && url.IndexOf("/documents?", StringComparison.OrdinalIgnoreCase) > -1;
        }

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetDocumentUrl(string id)
        {
            return string.Format(CultureInfo.InvariantCulture, "documents/{0}", id);
        }

        /// <summary>
        /// Determines whether the specified value is valid document metadata.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns true if valid; otherwise false.</returns>
        public static bool IsValidDocumentMetadata(string value)
        {
            var invalidMetaFieldValues = ConfigurationParameter.InvalidMetaFieldValues;
            return string.IsNullOrWhiteSpace(invalidMetaFieldValues) || string.IsNullOrWhiteSpace(value) || !Array.Exists(invalidMetaFieldValues.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries), x => string.Equals(x, value, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets the source permalink.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Return permalink of source with respect to display code.
        /// </returns>
        public static string GetSourcePermalink(string sourceId)
        {
            return !string.IsNullOrWhiteSpace(sourceId) ? string.Format(CultureInfo.InvariantCulture, "permalink?sourceId={0}", sourceId.ToUrlEncode()) : null;
        }

        /// <summary>
        /// Gets the dossier note URL.
        /// </summary>
        /// <param name="uuid">The UUID.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Returns url</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetDossierNoteUrl(string uuid, string subSiteCode)
        {
            if (!string.IsNullOrWhiteSpace(uuid))
            {
                var dossierNoteUrl = string.Concat(CultureInfo.InvariantCulture, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, subSiteCode).Trim().TrimEnd("/".ToCharArray()), ConfigurationParameter.DossierNoteUrlFormat);
                return string.Format(CultureInfo.InvariantCulture, dossierNoteUrl, uuid);
            }
            return null;
        }

        /// <summary>
        /// Gets the jurisdiction.
        /// </summary>
        /// <param name="jurisdictionHf">The jurisdiction hf.</param>
        /// <returns>Returns jurisdiction</returns>
        public static string GetJurisdiction(ICollection<string> jurisdictionHf)
        {
            if (jurisdictionHf != null && jurisdictionHf.Count > 0)
            {
                var firstLevel = jurisdictionHf.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x) && x.StartsWith("0|", StringComparison.Ordinal));
                if (firstLevel != null)
                {
                    var index = firstLevel.IndexOf("_", StringComparison.Ordinal);
                    if (index > -1 && firstLevel.Length > index+1)
                    {
                        return firstLevel.Substring(index + 1);
                    }
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the type of the document.
        /// </summary>
        /// <param name="jurisdictionHf">The jurisdiction hf.</param>
        /// <returns>Returns type of the document</returns>
        public static string GetDocumentType(ICollection<string> jurisdictionHf)
        {
            if (jurisdictionHf != null && jurisdictionHf.Count > 0)
            {
                var secondLevel = jurisdictionHf.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x) && x.StartsWith("1|", StringComparison.Ordinal));
                if (secondLevel != null)
                {
                    var data = NavigationUtility.ParseFilterValue(secondLevel);
                    if (data != null)
                    {
                        return data.Value;
                    }
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Determines whether to show secondary title, if summary text does not duplicate it.
        /// </summary>
        /// <param name="secondaryTitle">The secondary title.</param>
        /// <param name="summary">The summary.</param>
        public static bool IsShowSecondaryTitle(string secondaryTitle, string summary)
        {
            if (string.IsNullOrWhiteSpace(secondaryTitle))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(summary))
            {
                return true;
            }
            const int lengthToCompare = ConfigurationParameter.SubtitleAndSummaryComparisonLength;
            secondaryTitle = secondaryTitle.Length > lengthToCompare ? secondaryTitle.Substring(0, lengthToCompare) : secondaryTitle;
            summary = summary.Length > lengthToCompare ? summary.Substring(0, lengthToCompare) : summary;
            return summary.IndexOf(secondaryTitle, StringComparison.OrdinalIgnoreCase) == -1;
        }

        /// <summary>
        /// Determines whether the specified URL is local file.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        ///   <c>true</c> if the specified URL is local file; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsLocalFile(string url)
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                var fileRegex = new Regex("^file:", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                return fileRegex.IsMatch(url);
            }
            return false;
        }

        /// <summary>
        /// Gets the extension.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns extension.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static string GetExtension(string url)
        {
            var extenstion = string.Empty;
            if (!string.IsNullOrWhiteSpace(url))
            {
                try
                {
                    extenstion = Path.GetExtension(PathFormatter.RemoveInvalidCharsFromPath(new Uri(url).LocalPath))?.Replace(".", "");
                }
                catch
                {
                    // ignored
                }
            }
            return extenstion;
        }

        /// <summary>
        /// Gets the type of the content.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <returns>Returns type of the content.</returns>
        public static string GetContentType(string contentType)
        {
            var finalContentType = string.Empty;
            var contentTypes = new List<string>
            {
                ContentType.Pdf,
                ContentType.Html,
                ContentType.Xod,
                ContentType.Xml,
                ContentType.Text,
                ContentType.Csv,
                ContentType.Word2003,
                ContentType.Word,
                ContentType.Excel2003,
                ContentType.Excel,
                ContentType.PowerPoint2003,
                ContentType.PowerPoint,
                ContentType.Rtf,
                ContentType.Gif,
                ContentType.Png,
                ContentType.Jpeg,
                ContentType.Bmp
            };
            if (!string.IsNullOrWhiteSpace(contentType))
            {
                finalContentType = contentTypes.Find(x => contentType.IndexOf(x, StringComparison.OrdinalIgnoreCase) > -1);
            }
            return finalContentType ?? string.Empty;
        } 

        #endregion
    }
}
