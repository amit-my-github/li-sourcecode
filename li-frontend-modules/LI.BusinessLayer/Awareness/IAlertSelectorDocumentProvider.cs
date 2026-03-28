using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert selector document provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlertSelectorDocumentProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the processed document.
        /// </summary>
        /// <param name="resultDocuments">The result documents.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the processed document.
        /// </returns>
        ICollection<string> GetProcessedDocument(ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments, int alertId, int userId);

        #endregion
    }
}
