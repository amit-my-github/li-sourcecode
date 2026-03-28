using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface of Bookshop Provider Unit Of Work Class
    /// </summary>
    public interface IBookshopProviderUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }
        
        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }
        
        /// <summary>
        /// Gets the open access book repository.
        /// </summary>
        /// <value>
        /// The open access book repository.
        /// </value>
        IOpenAccessBookRepository OpenAccessBookRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        #endregion
    }
}