using System.Collections.Generic;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Web content service proxy class
    /// </summary>
    public class WebContentServiceProxy : ServiceProxyBase, IWebContentServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WebContentServiceProxy" /> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public WebContentServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Content/WebContent/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the web content by keys.
        /// </summary>
        /// <param name="keys">The keys.</param>
        /// <returns>
        /// Returns content list
        /// </returns>
        public Dictionary<string, string> GetWebContentByKeys(List<string> keys)
        {
            return MakeRequest<Dictionary<string, string>, List<string>>("GetWebContentByKeys",
                                                                      ServiceRequestType.Post, keys);
        }

        /// <summary>
        /// Gets the web content by key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        public string GetWebContentByKey(string key)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"key", key}
                };
            return GetRequest<string>("GetWebContentByKey", queryParam);
        }
        
        /// <summary>
        /// Gets the content of the reset password page.
        /// </summary>
        /// <returns>
        /// Returns reset password content list
        /// </returns>
        public Dictionary<string, string> GetResetPasswordPageContent()
        {
            return GetRequest<Dictionary<string, string>>("GetResetPasswordPageContent", null);
        }

        #endregion
    }
}
