using LI.Model.BusinessModel.HealthCheck;

namespace LI.ServiceProxy.Health
{
    /// <summary>
    /// Health check service proxy class
    /// </summary>
    public class HealthServiceProxy : ServiceProxyBase, IHealthServiceProxy
    {

        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="HealthServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HealthServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Health/Status/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the health.
        /// </summary>
        /// <returns>
        /// Return health status model
        /// </returns>
        public HealthStatus GetStatus()
        {
            return GetRequest<HealthStatus>("GetStatus", null);
        }

        #endregion
        
    }
}
