using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Internal content unit of work interface
    /// </summary>
    public interface IInternalContentUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        IInternalContentRepository InternalContentRepository { get; }

        /// <summary>
        /// Gets the internal content author repository.
        /// </summary>
        /// <value>
        /// The internal content author repository.
        /// </value>
        IInternalContentAuthorRepository InternalContentAuthorRepository { get; }

        /// <summary>
        /// Gets the internal content keyword repository.
        /// </summary>
        /// <value>
        /// The internal content keyword repository.
        /// </value>
        IInternalContentKeywordRepository InternalContentKeywordRepository { get; }

        /// <summary>
        /// Gets the internal content law area repository.
        /// </summary>
        /// <value>
        /// The internal content law area repository.
        /// </value>
        IInternalContentLawAreaRepository InternalContentLawAreaRepository { get; }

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

        #endregion
    }
}