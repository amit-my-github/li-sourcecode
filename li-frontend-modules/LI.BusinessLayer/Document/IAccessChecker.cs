using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for access checker.
    /// </summary>
    public interface IAccessChecker : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified document identifier has access.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Check document access based solr.</returns>
        bool HasAccess(string documentId, int userId);

        /// <summary>
        /// Determines whether is allow to use document API.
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

        /// <summary>
        /// Gets the document with access check.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document access check response
        /// </returns>
        DocumentAccessCheckResponse GetDocumentWithAccessCheck(DocumentAccessCheckRequest requestData);

        /// <summary>
        /// Gets the document by URL with access check.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document by URL with access check response
        /// </returns>
        DocumentByUrlWithAccessCheckResponse GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest requestData);

        #endregion
    }
}
