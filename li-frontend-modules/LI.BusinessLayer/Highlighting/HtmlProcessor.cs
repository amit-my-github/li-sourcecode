using LI.BusinessLayer.Highlighting.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Highlighting
{
    /// <summary>
    /// HTML processor class
    /// </summary>
    public static class HtmlProcessor
    {
        #region Methods

        /// <summary>
        /// Replaces the relative to absolute URL.
        /// </summary>
        /// <param name="htmlText">The HTML text.</param>
        /// <param name="currentCompleteUrl">The current complete URL.</param>
        /// <param name="highlightingData">The highlighting data.</param>
        /// <param name="documentOpenUrl">The document open URL.</param>
        /// <returns>
        /// Returns html text containing replaced relative url to absolute url
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "3#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        public static string ReplaceRelativeToAbsoluteUrl(string htmlText, string currentCompleteUrl, HighlightingData highlightingData, string documentOpenUrl)
        {
            var resultHtmlText = htmlText;
            var currentUrl = string.Empty;

            if (!string.IsNullOrWhiteSpace(htmlText) && !string.IsNullOrWhiteSpace(currentCompleteUrl))
            {
                // http://view.scws3.sdu.nl/cmt/BR-W0173-5:20.aspx?token=dmVyc2lvbj0xJmFjY291bnQ9bGVnYWxpbnRlbGxpZ2VuY2UmZGF0ZT0yMDEwLTExLTIzKzExJTNBMDklM0E0MSZjaGVja3N1bT05Mjg4ZDVlMDIzNWU3MmY3N2FiNzM0ZDAyMjM1NzMzMw==
                // Above URL contains [:]; This needs to be replaced, otherwise tech error is reported [System.NotSupportedException: The given path's format is not supported.] on line[if ((new FileInfo(uriBuilder.Path).Name + uriBuilder.Query).Length > 0)]
                currentCompleteUrl = ProcessSpecialCharacters(currentCompleteUrl, true);

                // Get the current directory of a given url-link
                var uriBuilder = new UriBuilder(currentCompleteUrl);
                if ((new FileInfo(uriBuilder.Path).Name + uriBuilder.Query).Length > 0)
                {
                    currentUrl = currentCompleteUrl.Replace(new FileInfo(uriBuilder.Path).Name + uriBuilder.Query, string.Empty);
                }

                // Get the host name of a given url-link for a not root path
                var host = currentCompleteUrl;
                if (!string.Equals(uriBuilder.Path + uriBuilder.Query, "/", StringComparison.Ordinal))
                {
                    host = currentCompleteUrl.Replace(uriBuilder.Path + uriBuilder.Query, string.Empty);
                }

                // Url-link and host always have to end with the '/' character
                if (!currentUrl.EndsWith("/", StringComparison.Ordinal))
                {
                    currentUrl = currentUrl + "/";
                }
                if (!host.EndsWith("/", StringComparison.Ordinal))
                {
                    host = host + "/";
                }

                currentUrl = ProcessSpecialCharacters(currentUrl, false);
                host = ProcessSpecialCharacters(host, false);

                resultHtmlText = ProcessHost(resultHtmlText, host, currentUrl, highlightingData, documentOpenUrl);

                resultHtmlText = Regex.Replace(resultHtmlText, "(link|src|href|background|data\\-main|action)(=[\"'])(?!#)(?!http|https|ftp)/(?!/)", "$1$2" + host, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300));

                // Define the regular expression for javascript link references with '@@@@' to replace for path setting
                var regularExpression = "(@import url\\()(.*?)([\"'])@@@@(.*?)([\"'])";

                // Change all relative path to absolute path
                resultHtmlText = Regex.Replace(resultHtmlText, regularExpression.Replace("@@@@", "(?!/)"), "$1$2$3" + currentUrl + "$4$5", RegexOptions.IgnoreCase | RegexOptions.Multiline, TimeSpan.FromSeconds(300));

                if (highlightingData != null && !string.IsNullOrWhiteSpace(highlightingData.SourceDocumentUrl) && highlightingData.SourceDocumentUrl.IndexOf("http://cgb.nl", StringComparison.OrdinalIgnoreCase) > -1)
                {
                    // Convert [<style type="text/css" media="all">@import "/modules/node/node.css";</style>] to absolute URL
                    regularExpression = "(@import)(.*?)([\"'])@@@@(.*?)([\"'])";
                }

                //Change all root path to absolute path
                resultHtmlText = Regex.Replace(resultHtmlText, regularExpression.Replace("@@@@", "/"), "$1$2$3" + host + "$4$5", RegexOptions.IgnoreCase | RegexOptions.Multiline, TimeSpan.FromSeconds(300));

                //Corrections for wrong endings because of double slashes in the links
                if (resultHtmlText.Length > 0 && !string.Equals(currentUrl, "/", StringComparison.Ordinal))
                {
                    resultHtmlText = resultHtmlText.Replace(currentUrl + "/", currentUrl);
                }

                // If there is video included in the page and it has a relative URL, it creates problem.
                // So we are setting the base href to the host so that the player will take it as the base URL. [LEGI-1131 related.]
                if (!string.IsNullOrWhiteSpace(host) && host.IndexOf("www.rijksoverheid.nl", StringComparison.OrdinalIgnoreCase) > -1 && !Regex.IsMatch(resultHtmlText, "<base\\s+href\\s*=\\s*\"(http://|https://)", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300)))
                {
                    resultHtmlText = resultHtmlText.Replace("<head>", "<head><base  href=\"" + host + "\"/>");
                }
            }
            return resultHtmlText;
        }

        /// <summary>
        /// Replaces the new lines with space, from the given string/text..
        /// </summary>
        /// <param name="inputText">The input text.</param>
        /// <returns>
        /// Returns string/text having new lines replaced by space
        /// </returns>
        public static string ReplaceNewLinesWithSpace(string inputText)
        {
            var resultText = inputText;
            if (!string.IsNullOrWhiteSpace(inputText))
            {
                resultText = inputText.Replace("\r\n", " ");
                resultText = resultText.Replace("\n", " ");
                var regularExpression = new Regex("\\s+", RegexOptions.None, TimeSpan.FromSeconds(300));
                resultText = regularExpression.Replace(resultText.Trim(), " ");
            }
            return resultText;
        }

        /// <summary>
        /// Removes HTML tags along with some special characters, from the given string/text
        /// </summary>
        /// <param name="htmlText">The html text.</param>
        /// <returns>
        /// Returns string/text with removed Html.
        /// </returns>
        public static string RemoveHtml(string htmlText)
        {
            if (!string.IsNullOrWhiteSpace(htmlText))
            {
                var regularExpression = new Regex("<[^>]*>", RegexOptions.None, TimeSpan.FromSeconds(300));
                var regularExpressionStyle = new Regex("<style[^>]*>[\\s\\S]*?</style>", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(300));
                var regularExpressionXml = new Regex("<xml[^>]*>[\\s\\S]*?</xml>", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(300));
                htmlText = htmlText.Replace("<br>", "\r\n");
                htmlText = regularExpressionStyle.Replace(htmlText, string.Empty);
                htmlText = regularExpressionXml.Replace(htmlText, string.Empty);
                var resultText = regularExpression.Replace(htmlText, string.Empty);
                resultText = resultText.Replace("&quote;", "\"");
                resultText = resultText.Replace("&#039;", "\'");
                if (!string.IsNullOrWhiteSpace(resultText))
                {
                    resultText = resultText.Replace("&nbsp;", " ");
                    resultText = resultText.Replace("\r", " ");
                    return resultText.Trim();
                } 
            }
            return string.Empty;
        }

        /// <summary>
        /// Processes the special characters.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="encode">if set to <c>true</c>encode.</param>
        /// <returns>
        /// Returns URL string after processing special characters in it.
        /// </returns>
        private static string ProcessSpecialCharacters(string url, bool encode)
        {
            var finalUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(url))
            {
                const string colon = "__COLON__";
                const string star = "__STAR__";
                var mappings = new Dictionary<string, string>
                {
                    { ":", colon },
                    { "*", star }
                };
                finalUrl = url;
                foreach (var mapping in mappings)
                {
                    finalUrl = encode ? finalUrl.Replace(mapping.Key, mapping.Value) : finalUrl.Replace(mapping.Value, mapping.Key);
                }

                if (encode)
                {
                    finalUrl = finalUrl.Replace("https" + colon, "https:").Replace("http" + colon, "http:");
                }
            }
            return finalUrl;
        }

        /// <summary>
        /// Processes the host.
        /// </summary>
        /// <param name="resultHtmlText">The result HTML text.</param>
        /// <param name="host">The host.</param>
        /// <param name="currentUrl">The current URL.</param>
        /// <param name="highlightingData">The highlighting data.</param>
        /// <param name="documentOpenUrl">The document open URL.</param>
        /// <returns>
        /// Returns html text containing replaced relative url to absolute url based on the host
        /// </returns>
        private static string ProcessHost(string resultHtmlText, string host, string currentUrl, HighlightingData highlightingData, string documentOpenUrl)
        {
            if (!string.IsNullOrWhiteSpace(host) && (host.IndexOf("http://eur-lex.europa.eu", StringComparison.OrdinalIgnoreCase) > -1 || host.IndexOf("https://eur-lex.europa.eu", StringComparison.OrdinalIgnoreCase) > -1))
            {
                // Replace [location.host] with [eur-lex.europa.eu]
                resultHtmlText = Regex.Replace(resultHtmlText, "location.host", "\"" + host.Replace("https://", string.Empty).Replace("http://", string.Empty) + "\"", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300));
                if (Regex.IsMatch(resultHtmlText, "<base\\s+href\\s*=\\s*\"(http://|https://)", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300)))
                {
                    // Find <base href="http://eur-lex.europa.eu/"> like patterns; if it exists then we can be sure that Browser will render links/images properly (by respecting <base> tag)
                    return resultHtmlText;
                }
            }

            // Change all relative path to absolute path
            if (!string.IsNullOrWhiteSpace(host) && host.IndexOf("afm.nl", StringComparison.OrdinalIgnoreCase) > -1)
            {
                // ns_1.src=ns_l;}else{d.write(' < img src = '+ns_l+' width = "1" height = "1" > ');}}
                // becomes
                // ns_1.src=ns_l;}else{d.write(' < img src = 'http://www.afm.nl/marktpartijen/+ns_l+' width = "1" height = "1" > ');}}
                // otherwise
                resultHtmlText = Regex.Replace(resultHtmlText, "(link|src|href|background|action)(=[\"'])(?!#)(?!http|https|ftp|mailto:|file:|javascript:|vbscript:|jscript:|vbs:|ymsgr:|data:|\"\\s*\\+)(?!/)", "$1$2" + currentUrl, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300));
            }
            else
            {
                // To avoid the problem of relative path with the action attribute;
                // its better to make it an absolute path;but only when its NOT SSO.
                var pattern = "(link|src|href|background|action)(=[\"'])(?!#)(?!http|https|ftp|\"\\s*\\+|mailto:|file:|javascript:|vbscript:|jscript:|vbs:|ymsgr:|data:)(?!/)";

                if (highlightingData != null && highlightingData.IsPublisherSso)
                {
                    // As discussed with Jaco on 3Feb2011, SDU publisher sso (http://view.scws3.sdu.nl) is more important than Berghauser Pont; Also, these both are not activated for HL on production
                    // Note that, Form's Action attribute is kept as is and also discussed with LI on the same; it has been decided to keep it like that due to its complexities etc(whole proxy app otherwise needed in HL!)
                    var highlightingInstance = new HighlightingInstance
                    {
                        HighlightingData = highlightingData,
                        DocumentOpenUrl = documentOpenUrl
                    };
                    var replaceDelegateAnchor = new MatchEvaluator(highlightingInstance.PublisherSsoLinkMatchReplaceHandler);
                    var rx = new Regex("(?<prefix><a.*?href=[\"'])(?<url>.*?)(?<suffix>[\"'].*?>(?<name>.*?)</a>)", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300));
                    resultHtmlText = rx.Replace(resultHtmlText, replaceDelegateAnchor);
                    pattern = pattern.Replace("|action", string.Empty); // Remove the action from the pattern in case of SSO.
                }
                resultHtmlText = Regex.Replace(resultHtmlText, pattern, "$1$2" + currentUrl, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300));
            }

            // Change all root path to absolute path
            if (!string.IsNullOrWhiteSpace(host) && (host.IndexOf("http://eur-lex.europa.eu", StringComparison.OrdinalIgnoreCase) > -1 || host.IndexOf("https://eur-lex.europa.eu", StringComparison.OrdinalIgnoreCase) > -1))
            {
                // <style type="text/css" media="all">@import url(lex/css/lex-screen.css);</style><style type="text/css" media="all">@import url(lex/css/harmonization.css);</style>
                // was becoming
                // <style type="text/css" media="all">@import url(lex/css/lex-screen.css);</style><style type="http://eur-lex.europa.eu/smartapi/cgi/text/css" media="all">@import url(lex/css/harmonization.css);</style>
                // So, CSS [Type] attribute was disturbed
                var importWithoutDoubleQuote = "(@import\\s+url\\s*\\()\\s*(?!\")(.*?)(\\))";
                resultHtmlText = Regex.Replace(resultHtmlText, importWithoutDoubleQuote, "$1\"$2\"$3", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline, TimeSpan.FromSeconds(300));
                // Above replacement is needed since below regex only sense[@import url("lex/css/harmonization.css") - import with Double / Single quotes
                // Well.... after implementing 12293, it has been seen that layout still distorted for eur-lex; so, further investigations resulted that
                // <base href="http://eur-lex.europa.eu/">
                // above tag was playing role; so, we can keep urls relative only; Infact, we don't need replace any tags!!! to absolute path or so
            }
            return resultHtmlText;
        }
        
        #endregion
    }
}
