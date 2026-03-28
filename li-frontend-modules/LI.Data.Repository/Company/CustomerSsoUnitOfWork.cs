
namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer sso unit of work class
    /// </summary>
    public class CustomerSsoUnitOfWork : ICompanySsoUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The customer sso details repository
        /// </summary>
        private readonly ICustomerSsoDetailsRepository _customerSsoDetailsRepository;

        /// <summary>
        /// The customer email suffix repository
        /// </summary>
        private readonly ICustomerEmailSuffixRepository _customerEmailSuffixRepository;

        /// <summary>
        /// The customer ip repository
        /// </summary>
        private readonly ICustomerIpRepository _customerIpRepository;

        /// <summary>
        /// The Company sso configuration repository
        /// </summary>
        private readonly ICustomerSsoConfigurationRepository _customerSsoConfigurationRepository;
        
        /// <summary>
        /// The Company sso configuration repository
        /// </summary>
        private readonly ICustomerSsoSetupRepository _customerSsoSetupRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerSsoUnitOfWork"/> class.
        /// </summary>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        /// <param name="customerEmailSuffixRepository">The customer email suffix repository.</param>
        /// <param name="customerIpRepository">The customer ip repository.</param>
        /// <param name="customerSsoConfigurationRepository">The customer configuration details repository.</param>
        /// <param name="customerSsoSetupRepository">The customer sso setup.</param>
        public CustomerSsoUnitOfWork(ICustomerSsoDetailsRepository customerSsoDetailsRepository, ICustomerEmailSuffixRepository customerEmailSuffixRepository, ICustomerIpRepository customerIpRepository, ICustomerSsoConfigurationRepository customerSsoConfigurationRepository, 
            ICustomerSsoSetupRepository customerSsoSetupRepository)
        {
            _customerEmailSuffixRepository = customerEmailSuffixRepository;
            _customerIpRepository = customerIpRepository;
            _customerSsoDetailsRepository = customerSsoDetailsRepository;
            _customerSsoConfigurationRepository = customerSsoConfigurationRepository;
            _customerSsoSetupRepository = customerSsoSetupRepository;
        }
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        public ICustomerSsoDetailsRepository CustomerSsoDetailsRepository
        {
            get { return _customerSsoDetailsRepository; }
        }

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        public ICustomerEmailSuffixRepository CustomerEmailSuffixRepository
        {
            get { return _customerEmailSuffixRepository; }
        }

        /// <summary>
        /// Gets the customer ip repository.
        /// </summary>
        /// <value>
        /// The customer ip repository.
        /// </value>
        public ICustomerIpRepository CustomerIpRepository
        {
            get { return _customerIpRepository; }
        }

        /// <summary>
        /// Gets the customer sso configuration repository.
        /// </summary>
        /// <value>
        /// The customer sso configuration repository.
        /// </value>
        public ICustomerSsoConfigurationRepository CustomerSsoConfigurationRepository
        {
            get { return _customerSsoConfigurationRepository; }
        }
        
        /// <summary>
        /// Gets the customer sso configuration repository.
        /// </summary>
        /// <value>
        /// The customer o configuration repository.
        /// </value>
        public ICustomerSsoSetupRepository CustomerSsoSetupRepository
        {
            get { return _customerSsoSetupRepository; }
        }

        #endregion

    }
}
