using LI.Model.BusinessModel.Digibieb;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Interface for the digibieb bookshop provider.
    /// </summary>
    public interface IDigibiebBookshopProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the buyable books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns digibieb navigation and books list
        /// </returns>
        DigibiebBookshopResponse GetBooks(DigibiebBookshopRequest request);

        /// <summary>
        /// Gets the book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Gets the book
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        DigibiebBookshopResponse GetBook(string isbn, int companyId, int userId);

        #endregion

    }
}