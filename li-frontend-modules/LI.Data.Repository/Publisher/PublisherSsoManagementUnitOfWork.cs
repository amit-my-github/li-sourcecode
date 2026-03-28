namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher sso management unit of work class
    /// </summary>
    public class PublisherSsoManagementUnitOfWork :  IPublisherSsoManagementUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ISsoDetailRepository _ssoDetailRepository;
        
        /// <summary>
        /// The publisher sso URL prefix repository
        /// </summary>
        private readonly IPublisherSsoUrlPrefixRepository _publisherSsoUrlPrefixRepository;
       
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoManagementUnitOfWork"/> class.
        /// </summary>
        /// <param name="ssoDetailRepository">The sso detail repository.</param>
        /// <param name="publisherSsoUrlPrefixRepository">The publisher sso URL prefix repository.</param>
        public PublisherSsoManagementUnitOfWork(ISsoDetailRepository ssoDetailRepository, IPublisherSsoUrlPrefixRepository publisherSsoUrlPrefixRepository)
        {
            _ssoDetailRepository = ssoDetailRepository;
            _publisherSsoUrlPrefixRepository = publisherSsoUrlPrefixRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the sso detail repository.
        /// </summary>
        /// <value>
        /// The sso detail repository.
        /// </value>
        public ISsoDetailRepository SsoDetailRepository
        {
            get { return _ssoDetailRepository; }
        }

        /// <summary>
        /// Gets the publisher sso URL prefix repository.
        /// </summary>
        /// <value>
        /// The publisher sso URL prefix repository.
        /// </value>
        public IPublisherSsoUrlPrefixRepository PublisherSsoUrlPrefixRepository
        {
            get { return _publisherSsoUrlPrefixRepository; }
        }

        #endregion
    }
}
