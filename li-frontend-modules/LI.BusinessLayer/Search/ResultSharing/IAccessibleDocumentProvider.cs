using System.Collections.Generic;

namespace LI.BusinessLayer.Search.ResultSharing
{
    /// <summary>
    /// Interface for the accessible document provider
    /// </summary>
    public interface IAccessibleDocumentProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns accessible document ids
        /// </returns>
        ICollection<string> GetDocumentIds(ICollection<string> documentIds, int userId);

        #endregion
    }
}