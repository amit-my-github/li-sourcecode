using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the dossier management unit of work.
    /// </summary>
    public interface IDossierManagementUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        IDossierDocRepository DossierDocRepository { get; }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        IDossierNoteRepository DossierNoteRepository { get; }

        /// <summary>
        /// Gets the dossier document tag repository.
        /// </summary>
        /// <value>
        /// The dossier document tag repository.
        /// </value>
        IDossierDocTagRepository DossierDocTagRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        IAppUserRoleRepository AppUserRoleRepository { get; }

        /// <summary>
        /// Gets the shared dossier repository.
        /// </summary>
        /// <value>
        /// The shared dossier repository.
        /// </value>
        ISharedDossierRepository SharedDossierRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the document annotation repository.
        /// </summary>
        /// <value>
        /// The document annotation repository.
        /// </value>
        IDocumentAnnotationRepository DocumentAnnotationRepository { get; }

        #endregion
    }
}