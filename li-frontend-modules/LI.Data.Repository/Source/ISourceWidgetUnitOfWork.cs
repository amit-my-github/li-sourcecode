using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the source widget unit of work.
    /// </summary>
    public interface ISourceWidgetUnitOfWork
    {
        #region Properties

        /// <summary>
        /// The homepage bronnen repository.
        /// </summary>
        IHomepageBronnenRepository HomepageBronnenRepository { get; }

        /// <summary>
        /// The company repository.
        /// </summary>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// The user preferences repository.
        /// </summary>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// The application user repository.
        /// </summary>
        IAppUserRepository AppUserRepository {  get; }

        #endregion
    }
}
