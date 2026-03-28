using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source utility class
    /// </summary>
    public static class SourceUtility
    {
        #region Methods

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>
        /// Returns source types
        /// </returns>
        public static List<string> GetSourceTypes(IEnumerable<string> values)
        {
            return values?.Where(t => t != null && t.StartsWith("0|", StringComparison.Ordinal)).Select(NavigationUtility.ParseFilterValue).Select(t => t.Value).ToList();
        }

        /// <summary>
        /// Determines whether the specified source is searchable.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns true if searchable; otherwise false.</returns>
        public static bool IsSearchableSource(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && url.StartsWith("/search?", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether the specified URL is single document source.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns true if single document source; otherwise false.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsSingleDocumentSource(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && url.StartsWith("/documents/", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the hierarchy breadcrumb.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>
        /// Returns breadcrumb
        /// </returns>
        public static List<string> GetHierarchyBreadcrumb(IEnumerable<string> values)
        {
            var breadcrumb = new List<string>();
            if (values != null)
            {
                var entries = values.Last().Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray();
                if (entries.Length > 0)
                {
                    breadcrumb.AddRange(from entry in entries select entry.Split('_') into data where !string.IsNullOrWhiteSpace(data[data.Length - 1]) select data[data.Length - 1]);
                }
            }
            return breadcrumb;
        }

        /// <summary>
        /// Determines whether the specified source type is book.
        /// </summary>
        /// <param name="sourceType">Type of the source.</param>
        /// <returns>
        /// return true if source type is book
        /// </returns>
        public static bool IsBook(string sourceType)
        {
            return string.Equals(sourceType, SourceType.BookKiosk, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether the specified source is digibieb source.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// return true if searchable; otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsDigibiebSource(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && url.IndexOf(ConfigurationParameter.DigibiebContentUrlPattern, 0, StringComparison.OrdinalIgnoreCase) > -1;
        }

        #endregion
    }
}
