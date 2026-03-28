namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for access checker service proxy class.
    /// </summary>
    public interface IAccessCheckerServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified document identifier has access.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Check solr access.</returns>
        bool HasAccess(string documentId, int userId);

        /// <summary>
        /// Allows to use document API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is allow to use document API; otherwise, False.
        /// </returns>
        bool IsAllowToUseDocumentApi(int userId);

        /// <summary>
        /// Determines whether the specified user identifier is allow to use content API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is allow to use content API; otherwise, <c>false</c>.
        /// </returns>
        bool IsAllowToUseContentApi(int userId, string clientIpAddress);

        /// <summary>
        /// Determines whether the specified document identifier is accessible via content API.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified document identifier is accessible via content API; otherwise, <c>false</c>.
        /// </returns>
        bool IsAccessibleViaContentApi(string documentId, int userId);

        #endregion
    }
}
