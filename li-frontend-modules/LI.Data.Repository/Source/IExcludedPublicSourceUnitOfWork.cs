using LI.Data.Repository.Company;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for excluded public source unit of work.
    /// </summary>
    public interface IExcludedPublicSourceUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the publication title repository.
        /// </summary>
        /// <value>
        /// The publication title repository.
        /// </value>
        IPublicationTitleRepository PublicationTitleRepository { get; }

        /// <summary>
        /// Gets the excluded public source repository.
        /// </summary>
        /// <value>
        /// The excluded public source repository.
        /// </value>
        IExcludedPublicSourceRepository ExcludedPublicSourceRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the access rights profile repository.
        /// </summary>
        /// <value>
        /// The access rights profile repository.
        /// </value>
        IAccessRightsProfileRepository AccessRightsProfileRepository { get; }

        /// <summary>
        /// Gets the access rights profile detail repository.
        /// </summary>
        /// <value>
        /// The access rights profile detail repository.
        /// </value>
        IAccessRightsProfileDetailRepository AccessRightsProfileDetailRepository { get; }

        #endregion
    }
}
