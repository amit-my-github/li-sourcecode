using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Interface for academic books provider service proxy.
    /// </summary>
    public interface IBooksProviderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the academic books for sale.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns academic books for university users.
        /// </returns>
        BooksResponse GetAcademicBooks(BooksRequest request);


        /// <summary>
        /// Gets the academic book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns academic book for university users.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        Book GetAcademicBook(string isbn);

        #endregion
    }
}