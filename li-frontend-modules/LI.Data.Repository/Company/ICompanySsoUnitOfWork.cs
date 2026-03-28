
namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the company sso unit of work.
    /// </summary>
    public interface ICompanySsoUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        ICustomerEmailSuffixRepository CustomerEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        ICustomerSsoDetailsRepository CustomerSsoDetailsRepository { get; }

        /// <summary>
        /// Gets the customer ip repository.
        /// </summary>
        /// <value>
        /// The customer ip repository.
        /// </value>
        ICustomerIpRepository CustomerIpRepository { get; }

        /// <summary>
        /// Gets the customer sso configuration repository.
        /// </summary>
        /// <value>
        /// The customer o configuration repository.
        /// </value>
        ICustomerSsoConfigurationRepository CustomerSsoConfigurationRepository { get; }
        
        /// <summary>
        /// Gets the customer sso configuration repository.
        /// </summary>
        /// <value>
        /// The customer o configuration repository.
        /// </value>
        ICustomerSsoSetupRepository CustomerSsoSetupRepository { get; }

        #endregion
    }
}
