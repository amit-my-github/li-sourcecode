using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the activate user account unit of work.
    /// </summary>
    public interface IActivateUserAccountUnitOfWork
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
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// The batch job repository
        /// </summary>
        IBatchJobRepository BatchJobRepository { get; }

        #endregion
    }
}
