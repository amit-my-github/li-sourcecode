using LI.Data.Repository.Company;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the authentication unit of work.
    /// </summary>
    public interface IAuthenticationUnitOfWork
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
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        ICustomerEmailSuffixRepository CustomerEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the application user extra data repository.
        /// </summary>
        /// <value>
        /// The application user extra data repository.
        /// </value>
        IAppUserExtraDataRepository AppUserExtraDataRepository { get; }

        #endregion
    }
}
