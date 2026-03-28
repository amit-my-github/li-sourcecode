using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier option unit of work interface class.
    /// </summary>
    public interface IDossierOptionUnitOfWork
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
        /// Gets the shared dossier repository.
        /// </summary>
        /// <value>
        /// The shared dossier repository.
        /// </value>
        ISharedDossierRepository SharedDossierRepository { get; }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        IAppUserRoleRepository AppUserRoleRepository { get; }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        #endregion
    }
}