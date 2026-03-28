using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the custom filter option provider unit of work.
    /// </summary>
    public interface ICustomFilterOptionProviderUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the share pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The share pre selection profiles repository.
        /// </value>
        ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository { get; }

        #endregion
    }
}
