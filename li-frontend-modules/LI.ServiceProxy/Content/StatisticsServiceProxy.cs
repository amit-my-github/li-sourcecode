using System.Collections.Generic;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Statistics service proxy class
    /// </summary>
    public class StatisticsServiceProxy : ServiceProxyBase, IStatisticsServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsServiceProxy" /> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public StatisticsServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Content/Statistics/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the name of the script by.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns script
        /// </returns>
        public string GetScriptByName(string name)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"name", name}
            };
            return GetRequest<string>("GetScriptByName", queryParam);
        }

        #endregion
    }
}
