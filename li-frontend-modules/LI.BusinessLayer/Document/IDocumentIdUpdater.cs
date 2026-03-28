namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document identifier updater.
    /// </summary>
    public interface IDocumentIdUpdater : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Updates the document ids.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        void UpdateDocumentId(string oldDocumentId, string newDocumentId);

        #endregion

    }
}
