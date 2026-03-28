using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for the catalog widget unit of work.
    /// </summary>
    public interface ICatalogWidgetUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the homepage library catalog repository.
        /// </summary>
        /// <value>
        /// The homepage library catalog repository.
        /// </value>
        IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository { get; }

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        ILibraryCatalogRepository LibraryCatalogRepository { get; }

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
        ICompanyRepository CompanyRepository { get;  }

        #endregion
    }
}
