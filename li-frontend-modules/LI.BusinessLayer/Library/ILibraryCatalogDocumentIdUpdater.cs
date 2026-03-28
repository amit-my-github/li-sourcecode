namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the library catalog document identifier updater.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCatalogDocumentIdUpdater : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Updates the library catalog document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string UpdateLibraryCatalogDocumentIds(int companyId);

        #endregion
    }
}
