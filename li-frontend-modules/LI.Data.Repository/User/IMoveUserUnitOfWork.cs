using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the move user unit of work.
    /// </summary>
    public interface IMoveUserUnitOfWork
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
        /// Gets the access rights details repository.
        /// </summary>
        /// <value>
        /// The access rights details repository.
        /// </value>
        IAccessRightsDetailsRepository AccessRightsDetailsRepository { get; }

        /// <summary>
        /// Gets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        IUserAccessRepository UserAccessRepository { get; }

        /// <summary>
        /// Gets the feature user access repository.
        /// </summary>
        /// <value>
        /// The feature user access repository.
        /// </value>
        IFeatureUserAccessRepository FeatureUserAccessRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the company language access repository.
        /// </summary>
        /// <value>
        /// The company language access repository.
        /// </value>
        ICompanyLanguageAccessRepository CompanyLanguageAccessRepository { get; }

        #endregion
    }
}
