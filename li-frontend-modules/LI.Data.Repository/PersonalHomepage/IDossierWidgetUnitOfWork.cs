using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for dossier widget unit of work.
    /// </summary>
    public interface IDossierWidgetUnitOfWork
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
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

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
