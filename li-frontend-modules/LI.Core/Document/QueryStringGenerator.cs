using LI.Core.Extensions;
using System.Globalization;
using System.Text;

namespace LI.Core.Document
{
    /// <summary>
    /// Query string generator class
    /// </summary>
    public class QueryStringGenerator
    {
        #region Member variables

        /// <summary>
        /// The parameter format
        /// </summary>
        private const string ParameterFormat = "{0}={1}";

        /// <summary>
        /// The query string
        /// </summary>
        private StringBuilder _queryString;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the open from.
        /// </summary>
        /// <value>
        /// The open from.
        /// </value>
        public string OpenFrom { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the fallback.
        /// </summary>
        /// <value>
        /// The fallback.
        /// </value>
        public bool? Fallback { get; set; }

        /// <summary>
        /// Gets or sets the highlight.
        /// </summary>
        /// <value>
        /// The highlight.
        /// </value>
        public bool? Highlight { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates this instance.
        /// </summary>
        /// <returns>Returns query string</returns>
        public string Generate()
        {
            _queryString = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(OpenFrom))
            {
                AddQueryString("srcfrm", OpenFrom);
            }
            if (AlertId.HasValue && AlertId.Value > 0)
            {
                AddQueryString("alertId", AlertId.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (Fallback.HasValue)
            {
                AddQueryString("fb", Fallback.Value ? "1" : "0");
            }
            if (Highlight.HasValue)
            {
                AddQueryString("hl", Highlight.Value ? "1" : "0");
            }
            if (!string.IsNullOrWhiteSpace(Url))
            {
                AddQueryString("url", Url);
            }
            return _queryString.Length > 0 ? ("?" +  _queryString) : string.Empty;
        }

        /// <summary>
        /// Adds the query string.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        private void AddQueryString(string key, string value)
        {
            if (_queryString.Length > 0)
            {
                _queryString.Append("&");
            }
            _queryString.Append(string.Format(CultureInfo.InvariantCulture, ParameterFormat, key, value.ToUrlEncode()));
        }

        #endregion
    }
}
