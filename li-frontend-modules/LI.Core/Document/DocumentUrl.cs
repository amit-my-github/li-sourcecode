using LI.Core.Extensions;
using System.Collections.Generic;
using System.Globalization;

namespace LI.Core.Document
{
    /// <summary>
    /// Document URL class
    /// </summary>
    public class DocumentUrl
    {
        #region Properties

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the open from.
        /// </summary>
        /// <value>
        /// The open from.
        /// </value>
        public string OpenFrom { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from PHP.
        /// </summary>
        /// <value>
        /// true if this instance is from PHP; otherwise, false.
        /// </value>
        public bool IsFromPhp { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }

        /// <summary>
        /// Gets or sets the authentication.
        /// </summary>
        /// <value>
        /// The authentication.
        /// </value>
        public string Authentication { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <returns>
        /// Returns String
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public string GetDocumentUrl()
        {
            var parameters = new List<string>();
            const string parameterFormat = "{0}={1}";
            if (!string.IsNullOrWhiteSpace(OpenFrom))
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "srcfrm", OpenFrom.ToUrlEncode()));
            }
            if (!string.IsNullOrWhiteSpace(Publisher))
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "publisher", Publisher.ToUrlEncode()));
            }
            if (!string.IsNullOrWhiteSpace(Source))
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "source", Source.ToUrlEncode()));
            }
            if (IsFromPhp)
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "isfromphp", "1"));
            }
            if (!string.IsNullOrWhiteSpace(Url))
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "url", Url.ToUrlEncode()));
            }
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "stext", SearchText.ToUrlEncode()));
            }
            if (!string.IsNullOrWhiteSpace(SiteCode))
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "scode", SiteCode.ToUrlEncode()));
            }
            if (!string.IsNullOrWhiteSpace(Authentication))
            {
                parameters.Add(string.Format(CultureInfo.InvariantCulture, parameterFormat, "auth", Authentication.ToUrlEncode()));
            }
            return parameters.Count > 0 ? "?" + string.Join("&", parameters.ToArray()) : string.Empty;
        }

        #endregion
    }
}
