using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Integrations.Jira
{
    /// <summary>
    /// Jira manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IJiraManager" />
    [ExcludeFromCodeCoverage]
    public class JiraManager : BusinessBase, IJiraManager
    {
        #region Member variables

        /// <summary>
        /// The jira issue json provider
        /// </summary>
        private readonly IJiraIssueJsonProvider _jiraIssueJsonProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JiraManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="jiraIssueJsonProvider">The jira issue json provider.</param>
        public JiraManager(string subSiteCode, IJiraIssueJsonProvider jiraIssueJsonProvider)
        {
            _jiraIssueJsonProvider = jiraIssueJsonProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _jiraIssueJsonProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _jiraIssueJsonProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Creates the issue.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="jiraIssue">The jira issue.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool CreateIssue(JiraConfiguration configuration, JiraIssue jiraIssue)
        {
            if (configuration != null && jiraIssue != null)
            {
                var requestUrl = configuration.BaseUrl.TrimEnd('/') + "/issue";
                try
                {
                    var request = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    var authorization = "Basic " + GetEncodedCredential(configuration);
                    request.Headers.Add("Authorization", authorization);
                    var uri = new Uri(configuration.BaseUrl);
                    request.Headers.Add("Origin", uri.Scheme + "://" + uri.Host);
                    var data = _jiraIssueJsonProvider.GetJson(jiraIssue);
                    var byteData = Encoding.UTF8.GetBytes(data);
                    request.ContentLength = byteData.Length;
                    request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:100.0) Gecko/20100101 Firefox/100.0";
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

        /// <summary>
        /// Gets the encoded credential.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Returns encoded credential
        /// </returns>
        private static string GetEncodedCredential(JiraConfiguration configuration)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{configuration.UserName}:{configuration.Password}"));
        }

        #endregion
    }
}
