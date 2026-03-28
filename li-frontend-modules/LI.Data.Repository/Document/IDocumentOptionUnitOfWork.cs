using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document option unit of work.
    /// </summary>
    public interface IDocumentOptionUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the document bookmark repository.
        /// </summary>
        /// <value>
        /// The document bookmark repository.
        /// </value>
        IDocumentBookmarkRepository DocumentBookmarkRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        IInternalContentRepository InternalContentRepository { get; }

        #endregion
    }
}