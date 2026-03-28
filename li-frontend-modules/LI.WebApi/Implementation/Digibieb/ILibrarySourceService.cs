using LI.WebApi.Models.Version2.Digibieb;

namespace LI.WebApi.Implementation.Digibieb
{
    /// <summary>
    /// Interface for the library source service.
    /// </summary>
    public interface ILibrarySourceService : IImplementationBase
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance is authorized.
        /// </summary>
        /// <returns>
        /// Returns validation status.
        /// </returns>
        string IsAuthorized();

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library source response.
        /// </returns>
        LibrarySourceResponse GetLibrarySources(LibrarySourceRequest request);

        #endregion
    }
}
