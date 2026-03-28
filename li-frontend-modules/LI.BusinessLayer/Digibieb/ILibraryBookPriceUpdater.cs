namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the library book price updater.
    /// </summary>
    public interface ILibraryBookPriceUpdater : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Updates the price.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="price">The price.</param>
        /// <param name="publishingStatus">The publishing status.</param>
        /// <returns>
        /// Returns status code
        /// </returns>
        string UpdatePrice(string documentId, string publisher, string price, string publishingStatus);

        #endregion
    }
}
