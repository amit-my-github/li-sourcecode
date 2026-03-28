using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Integrations.MicrosoftTeams
{
    /// <summary>
    /// Microsoft teams client class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IMicrosoftTeamsClient" />
    [ExcludeFromCodeCoverage]
    public class MicrosoftTeamsClient : BusinessBase, IMicrosoftTeamsClient
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MicrosoftTeamsClient"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public MicrosoftTeamsClient(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Posts the message.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        public bool PostMessage(MicrosoftTeamsConfiguration configuration, MicrosoftTeamsMessage message)
        {
            if (configuration != null)
            {
                var requestUrl = configuration.BaseUrl;
                try
                {
                    var request = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    var data = JsonConvert.SerializeObject(message);
                    var byteData = Encoding.UTF8.GetBytes(data);
                    request.ContentLength = byteData.Length;
                    using (var postStream = request.GetRequestStream())
                    {
                        postStream.Write(byteData, 0, byteData.Length);
                    }
                    using (var response = (HttpWebResponse)request.GetResponse())
                    {
                        return response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Created;
                    }
                }
                catch (WebException ex)
                {
                    var remoteApplicationUrl = Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl;
                    if (ex.Response == null)
                    {
                        LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex + remoteApplicationUrl);
                    }
                    else
                    {
                        var responseText = string.Empty;
                        var responseStream = ex.Response.GetResponseStream();
                        if (responseStream != null)
                        {
                            using (var sr = new StreamReader(responseStream, Encoding.UTF8, true))
                            {
                                responseText = sr.ReadToEnd();
                            }
                        }

                        var errorMessage = Environment.NewLine + "[Stream Response]: " + responseText;
                        LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex + remoteApplicationUrl + errorMessage);
                    }
                }
            }
            return false;
        }

        #endregion
    }
}
