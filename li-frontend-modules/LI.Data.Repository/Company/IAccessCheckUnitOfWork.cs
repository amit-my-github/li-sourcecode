using LI.Data.Repository.User;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the access check unit of work.
    /// </summary>
    public interface IAccessCheckUnitOfWork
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
        /// Gets the content API white-listed ip address repository.
        /// </summary>
        /// <value>
        /// The content API white-listed ip address repository.
        /// </value>
        IContentApiWhitelistedIpAddressRepository ContentApiWhitelistedIpAddressRepository { get; }

        /// <summary>
        /// Gets the content API publisher access repository.
        /// </summary>
        /// <value>
        /// The content API publisher access repository.
        /// </value>
        IContentApiPublisherAccessRepository ContentApiPublisherAccessRepository { get; }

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

        #endregion
    }
}
