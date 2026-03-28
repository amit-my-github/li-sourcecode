using LI.Model.BusinessModel.Digibieb;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the digibieb publisher books provider.
    /// </summary>
    public interface IDigibiebPublisherBooksProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the books
        /// </returns>
        DigibiebPublisherBooksProviderResponse GetBooks(DigibiebPublisherBooksProviderRequest request);

        /// <summary>
        /// Exports the books data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of book data.
        /// </returns>
        byte[] Export(DigibiebPublisherBooksProviderRequest request);

        /// <summary>
        /// Gets the book transaction history for publisher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns book transaction history
        /// </returns>
        TransactionHistoryOverview GetBookTransactionHistoryForPublisher(BookTransactionHistoryRequest request);

    }
}
