using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the awareness box manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAwarenessBoxManager : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Commits the awareness box result.
        /// </summary>
        void Commit();

        /// <summary>
        /// Removes the duplicate.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="resultDocuments">The result documents.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns final list of documents after removing duplicate documents.
        /// </returns>
        ICollection<Model.BusinessModel.SearchV2.Document> RemoveDuplicate(int alertId, ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments, ICollection<string> documentIds);

        /// <summary>
        /// Updates the awareness box.
        /// </summary>
        /// <param name="request">The request.</param>
        void UpdateAwarenessBox(AddAwarenessDocumentRequest request);
        
        #endregion
    }
}
