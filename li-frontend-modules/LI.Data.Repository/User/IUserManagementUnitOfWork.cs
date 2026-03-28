using LI.Data.Repository.Company;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the user management unit of work.
    /// </summary>
    public interface IUserManagementUnitOfWork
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
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        ICustomerSsoDetailsRepository CustomerSsoDetailsRepository { get; }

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
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the self service email suffix repository.
        /// </summary>
        /// <value>
        /// The self service email suffix repository.
        /// </value>
        ISelfServiceEmailSuffixRepository SelfServiceEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the customer segment repository.
        /// </summary>
        /// <value>
        /// The customer segment repository.
        /// </value>
        ICustomerSegmentRepository CustomerSegmentRepository { get; }

        /// <summary>
        /// Gets the company site accesses repository.
        /// </summary>
        /// <value>
        /// The company site accesses repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessesRepository { get; }

        /// <summary>
        /// Gets the search result email history repository.
        /// </summary>
        /// <value>
        /// The search result email history repository.
        /// </value>
        ISearchResultEmailHistoryRepository SearchResultEmailHistoryRepository { get; }

        /// <summary>
        /// Gets the user field repository.
        /// </summary>
        /// <value>
        /// The user field repository.
        /// </value>
        IUserFieldRepository UserFieldRepository { get; }

        /// <summary>
        /// Gets the user professional role repository.
        /// </summary>
        /// <value>
        /// The user professional role repository.
        /// </value>
        IUserProfessionalRoleRepository UserProfessionalRoleRepository { get; }

        #endregion
    }
}
