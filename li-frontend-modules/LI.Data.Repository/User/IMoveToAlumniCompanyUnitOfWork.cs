using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Settings;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the move to alumni company unit of work.
    /// </summary>
    public interface IMoveToAlumniCompanyUnitOfWork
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
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the alumni user move queue repository.
        /// </summary>
        /// <value>
        /// The alumni user move queue repository.
        /// </value>
        IAlumniUserMoveQueueRepository AlumniUserMoveQueueRepository { get; }

        /// <summary>
        /// Gets the feature user access repository.
        /// </summary>
        /// <value>
        /// The feature user access repository.
        /// </value>
        IFeatureUserAccessRepository FeatureUserAccessRepository { get; }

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
        /// Gets the newsletter recipient repository.
        /// </summary>
        /// <value>
        /// The newsletter recipient repository.
        /// </value>
        INewsletterRecipientRepository NewsletterRecipientRepository { get; }

        /// <summary>
        /// Gets the newsletter external recipient repository.
        /// </summary>
        /// <value>
        /// The newsletter external recipient repository.
        /// </value>
        INewsletterExternalRecipientRepository NewsletterExternalRecipientRepository { get; }

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        ISharedAlertRepository SharedAlertRepository { get; }

        /// <summary>
        /// Gets the share alert dept repository.
        /// </summary>
        /// <value>
        /// The share alert dept repository.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
        IShareAlertDeptRepository ShareAlertDeptRepository { get; }

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the pre-selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre-selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the bookshop order repository.
        /// </summary>
        /// <value>
        /// The bookshop order repository.
        /// </value>
        IBookshopOrderRepository BookshopOrderRepository { get; }

        /// <summary>
        /// Gets the company language access repository.
        /// </summary>
        /// <value>
        /// The company language access repository.
        /// </value>
        ICompanyLanguageAccessRepository CompanyLanguageAccessRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the user field repository.
        /// </summary>
        /// <value>
        /// The user field repository.
        /// </value>
        IUserFieldRepository UserFieldRepository { get; }

        #endregion
    }
}
