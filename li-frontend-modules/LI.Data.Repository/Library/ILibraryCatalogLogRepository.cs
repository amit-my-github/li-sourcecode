using LI.Data.Entity;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog log repository.
    /// </summary>
    public interface ILibraryCatalogLogRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified library catalog log.
        /// </summary>
        /// <param name="libraryCatalogLog">The library catalog log.</param>
        void Add(LibraryCatalogLog libraryCatalogLog);

        #endregion
    }
}
