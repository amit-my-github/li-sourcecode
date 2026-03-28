using System;

namespace LI.Web.Core.Uri
{
    /// <summary>
    /// URI helper class
    /// </summary>
    public static class UriHelper
    {
        #region Methods

        /// <summary>
        /// Makes the relative URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns relative URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string MakeRelativeUrl(string url)
        {
            string relativeUrl;
            if (string.IsNullOrWhiteSpace(url) || (!url.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https:", StringComparison.OrdinalIgnoreCase)))
            {
                relativeUrl = url;
            }
            else
            {
                var index = url.IndexOf("://", StringComparison.Ordinal) + 3;
                var slashIndex = url.IndexOf("/", index, StringComparison.Ordinal);
                relativeUrl = slashIndex > -1 ? url.Substring(slashIndex) : "/";
            }
            return relativeUrl;
        }

        #endregion
    }
}