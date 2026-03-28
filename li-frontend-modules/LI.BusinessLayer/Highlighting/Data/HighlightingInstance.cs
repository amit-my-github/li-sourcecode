using LI.Core.Extensions;
using System;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// Highlight instance class
    /// </summary>
    public class HighlightingInstance
    {
        #region Properties

        /// <summary>
        /// Gets or sets the hl data.
        /// </summary>
        /// <value>
        /// The hl data.
        /// </value>
        public HighlightingData HighlightingData { get; set; }

        /// <summary>
        /// Gets or sets the document open URL.
        /// </summary>
        /// <value>
        /// The document open URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentOpenUrl { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Publishers the sso link match replace handler.
        /// </summary>
        /// <param name="match">The match.</param>
        /// <returns>
        /// Returns replaced URL for publisher sso match link
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        public string PublisherSsoLinkMatchReplaceHandler(Match match)
        {
            var replacedValue = string.Empty;
            if (match != null)
            {
                replacedValue = match.Value;
                var hrefUrl = match.Groups["url"].Value;
                var rxHttp = new Regex("^(http:|https:)", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Multiline, TimeSpan.FromSeconds(60));

                if (rxHttp.Matches(hrefUrl).Count == 0 && !string.IsNullOrWhiteSpace(HighlightingData.SourceDocumentUrl))
                {
                    var uri = new Uri(new Uri(HighlightingData.SourceDocumentUrl), hrefUrl);
                    hrefUrl = uri.ToString();
                }

                if (!hrefUrl.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) && !hrefUrl.StartsWith("#", StringComparison.OrdinalIgnoreCase))
                {
                    return match.Groups["prefix"].Value + DocumentOpenUrl + "?hl=0&hf=1&url=" + hrefUrl.ToUrlEncode() + match.Groups["suffix"].Value;
                }
            }
            return replacedValue;
        }

        /// <summary>
        /// The match replace handler for highlightings.
        /// </summary>
        /// <param name="match">The match.</param>
        /// <returns>
        /// Returns replaced HTML
        /// </returns>
        public string HighlightingMatchReplaceHandler(Match match)
        {
            var result = string.Empty;
            if (match != null)
            {
                result = match.Value;
                if (match.Length >= 2)
                {
                    var chars = new[] { "&#151;", "&#147;", "&#148;", "&#132;"}; // Dutch Minus, Dutch Opening quotes, Dutch Closing quotes, kind of subscript quote
                    var containsOddChars = false;
                    foreach (var ch in chars)
                    {
                        if (match.Groups[2].Value.Contains(ch))
                        {
                            containsOddChars = true;
                        }
                    }
                    if (!containsOddChars)
                    {
                        result = match.Groups[1].Value + match.Groups[2].Value.ToHtmlDecode().ToHtmlEncode();
                        result = result.Replace("&#160;", " "); // HtmlEncode(HtmlDecode("&nbsp;")) becomes &#160;  .. This creates problem in highlighting terms like, art.&#160;6:11
                        result = result.Replace("--&gt;", "-->"); //HtmlEncode(HtmlDecode("-->")) becomes --&gt;  .. This creates problem in <!--<meta name="OVERHEID.authority" title="RIJKSOVERHEID.Organisatie" content="Ministerie van Justitie en Veiligheid"/>-->
                    }
                }
            }
            return result;
        }

        #endregion
    }
}
