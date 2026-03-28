using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Custom filter option provider unit of work class
    /// </summary>
    /// <seealso cref="ICustomFilterOptionProviderUnitOfWork" />
    public class CustomFilterOptionProviderUnitOfWork : ICustomFilterOptionProviderUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterOptionProviderUnitOfWork"/> class.
        /// </summary>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="sharePreSelectionProfilesRepository">The share pre selection profiles repository.</param>
        public CustomFilterOptionProviderUnitOfWork(ICompanyRepository companyRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository, ISharePreSelectionProfilesRepository sharePreSelectionProfilesRepository)
        {
            CompanyRepository = companyRepository;
            PreSelectionProfilesRepository = preSelectionProfilesRepository;
            SharePreSelectionProfilesRepository = sharePreSelectionProfilesRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        public IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the share pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The share pre selection profiles repository.
        /// </value>
        public ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository { get; }

        #endregion
    }
}
