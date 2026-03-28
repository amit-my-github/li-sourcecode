using LI.Data.Repository.Company;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AccessCode
{
    /// <summary>
    /// Interface for the access code unit of work.
    /// </summary>
    public interface IAccessCodeUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets or sets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        IAccessCodeRepository AccessCodeRepository { get; }

        /// <summary>
        /// Gets or sets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets or sets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        IUserAccessRepository UserAccessRepository { get; }

        /// <summary>
        /// Gets or sets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets or sets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets or sets the application user extra data repository.
        /// </summary>
        /// <value>
        /// The application user extra data repository.
        /// </value>
        IAppUserExtraDataRepository AppUserExtraDataRepository { get; }

        /// <summary>
        /// Gets the publication title repository.
        /// </summary>
        /// <value>
        /// The publication title repository.
        /// </value>
        IPublicationTitleRepository PublicationTitleRepository { get; }

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        ICompanyAccessRepository CompanyAccessRepository { get; }

        /// <summary>
        /// Gets the user level access repository.
        /// </summary>
        /// <value>
        /// The user level access repository.
        /// </value>
        IUserLevelAccessRepository UserLevelAccessRepository { get; }

        #endregion
    }
}
