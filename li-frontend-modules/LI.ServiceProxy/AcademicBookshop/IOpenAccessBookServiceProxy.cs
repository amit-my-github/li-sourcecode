using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Interface for the open access book service proxy.
    /// </summary>
    public interface IOpenAccessBookServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns open access book list response
        /// </returns>
        OpenAccessBookListResponse GetOpenAccessBooks(OpenAccessBookRequest request);

        /// <summary>
        /// Deletes the open access book.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string DeleteOpenAccessBook(OpenAccessBookDeleteRequest request);

        /// <summary>
        /// Saves the open access book.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveOpenAccessBook(SaveOpenAccessBookRequest request);

        #endregion
    }
}
