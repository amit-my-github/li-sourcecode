using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature reader class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISpecialFeatureReader" />
    [ExcludeFromCodeCoverage]
    public class SpecialFeatureReader : BusinessBase, ISpecialFeatureReader
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureReader"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SpecialFeatureReader(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Downloads the data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>Returns JSON string.</returns>
        /// <exception cref="Exception"></exception>
        [SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        public string DownloadData(string requestUrl, SpecialFeatureLookupContent postContent)
        {
            string data = null;
            if (!string.IsNullOrWhiteSpace(requestUrl) && postContent != null)
            {
                HttpWebResponse resp = null;
                Stream resStream = null;
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
                    req.Method = WebRequestMethods.Http.Post;
                    req.Accept = ContentType.ApplicationJson;
                    req.ContentType = ContentType.ApplicationJson;
                    req.Timeout = ConfigurationParameter.SpecialFeatureReferenceLinkRequestTimeout;
                    var byteData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(postContent));
                    req.ContentLength = byteData.Length;
                    using (var postStream = req.GetRequestStream())
                    {
                        postStream.Write(byteData, 0, byteData.Length);
                    }
                    resp = (HttpWebResponse)req.GetResponse();
                    resStream = resp.GetResponseStream();
                    if (resStream != null)
                    {
                        using (var sr = new StreamReader(resStream, Encoding.UTF8, true))
                        {
                            resStream = null;
                            data = sr.ReadToEnd();
                        }
                    }
                }
                catch (WebException exception)
                {
                    LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
                }
                finally
                {
                    resStream?.Close();
                    resp?.Close();
                }
            }
            return data;
        }

        #endregion
    }
}
