using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the source access rights change unit of work.
    /// </summary>
    public interface ISourceAccessRightsChangeUnitOfWork
    {
        #region Properties

        /// <summary>
        /// The source access rights change repository
        /// </summary>
        ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository { get; }

        /// <summary>
        /// The company site access repository
        /// </summary>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// The application user repository
        /// </summary>
        IAppUserRepository AppUserRepository { get; }
        
        #endregion
    }
}
