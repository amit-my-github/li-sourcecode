using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Access checker service proxy class.
    /// </summary>
    public class AccessCheckerServiceProxy : ServiceProxyBase, IAccessCheckerServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCheckerServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AccessCheckerServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/AccessChecker";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified document identifier has access.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Check solr access.
        /// </returns>
        public bool HasAccess(string documentId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"documentId", documentId},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("HasAccess", queryParam);
        }

        /// <summary>
        /// Allows to use document API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is allow to use document API; otherwise, False.
        /// </returns>
        public bool IsAllowToUseDocumentApi(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("IsAllowToUseDocumentApi", queryParam);
        }

        /// <summary>
        /// Determines whether the specified user identifier is allow to use content API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is allow to use content API; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAllowToUseContentApi(int userId, string clientIpAddress)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"clientIpAddress", clientIpAddress}
            };
            return GetRequest<bool>("IsAllowToUseContentApi", queryParam);
        }

        /// <summary>
        /// Determines whether the specified document identifier is accessible via content API.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified document identifier is accessible via content API; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAccessibleViaContentApi(string documentId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"documentId", documentId},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("IsAccessibleViaContentApi", queryParam);
        }

        #endregion
    }
}
