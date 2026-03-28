using LI.Core.Common.Constants;
using LI.Core.Net;
using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Jel text search suggestion reader class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IJelTextSearchSuggestionReader" />
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    [ExcludeFromCodeCoverage]
    public class JelTextSearchSuggestionReader : BusinessBase, IJelTextSearchSuggestionReader
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelTextSearchSuggestionReader"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public JelTextSearchSuggestionReader(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Gets the jel text search suggestion data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <returns>
        /// Returns the data.
        /// </returns>
        public string GetJelTextSearchSuggestionData(string requestUrl)
        {
            var jsonString = string.Empty;
            HttpWebResponse response = null;
            Stream dataStream = null;
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
                request.Method = WebRequestMethods.Http.Get;
                request.Timeout = 30000;
                response = (HttpWebResponse)request.GetResponse();
                dataStream = response.GetResponseStream();
                if (dataStream != null)
                {
                    using (var reader = new StreamReader(dataStream, Encoding.GetEncoding("ISO-8859-1")))
                    {
                        dataStream = null;
                        jsonString = reader.ReadToEnd();
                    }
                }
            }
            catch (WebException exception)
            {
                var url = UrlProvider.RemoveQueryStringByKey(requestUrl?.Trim(), QueryStringKey.LexiconSecretToken);
                ApplicationLogManager.Logger.Error("Exception occured while fetching Jel suggestions: " + exception + Environment.NewLine + ErrorLogDetails.RemoteApplicationUrl + url);
            }
            finally
            {
                dataStream?.Close();
                response?.Close();
            }
            return jsonString;
        }

        #endregion
    }
}

