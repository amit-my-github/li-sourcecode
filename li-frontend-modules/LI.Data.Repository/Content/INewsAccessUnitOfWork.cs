using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the i news access unit of work 
    /// </summary>
    public interface INewsAccessUnitOfWork 
    {
        #region Properties

        /// <summary>
        /// The application user role repository.
        /// </summary>
        IAppUserRoleRepository AppUserRoleRepository { get; }

        /// <summary>
        /// The company site access repository.
        /// </summary>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// The news security role repository.
        /// </summary>
        INewsSecurityRoleRepository NewsSecurityRoleRepository { get; }

        /// <summary>
        /// The news access code repository.
        /// </summary>
        INewsAccessCodeRepository NewsAccessCodeRepository { get; }

        /// <summary>
        /// The news customer segment repository.
        /// </summary>
        INewsCustomerSegmentRepository NewsCustomerSegmentRepository { get; }

        /// <summary>
        /// Gets the news user mapping repository.
        /// </summary>
        /// <value>
        /// The news user mapping repository.
        /// </value>
        INewsUserMappingRepository NewsUserMappingRepository { get; }

        /// <summary>
        /// Gets the news language mapping repository.
        /// </summary>
        /// <value>
        /// The news language mapping repository.
        /// </value>
        INewsLanguageMappingRepository NewsLanguageMappingRepository { get; }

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