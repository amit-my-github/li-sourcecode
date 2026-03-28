using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the open access books provider.
    /// </summary>
    public interface IOpenAccessBooksProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Open access book list response
        /// </returns>
        OpenAccessBookListResponse GetOpenAccessBooks(OpenAccessBookRequest request);

        #endregion
    }
}
