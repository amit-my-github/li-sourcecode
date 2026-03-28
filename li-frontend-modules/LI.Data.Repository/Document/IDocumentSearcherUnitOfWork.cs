using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document searcher unit of work.
    /// </summary>
    public interface IDocumentSearcherUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the content API publisher access repository.
        /// </summary>
        /// <value>
        /// The content API publisher access repository.
        /// </value>
        IContentApiPublisherAccessRepository ContentApiPublisherAccessRepository { get; }

        /// <summary>
        /// Gets the document metadata repository.
        /// </summary>
        /// <value>
        /// The document metadata repository.
        /// </value>
        IDocumentMetadataRepository DocumentMetadataRepository { get;}

        #endregion
    }
}