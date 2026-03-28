using LI.Data.Repository.Company;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher sso dependency remover unit of work class
    /// </summary>
    public class PublisherSsoDependencyRemoverUnitOfWork : IPublisherSsoDependencyRemoverUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ICompanySsoSamlDataRepository _companySsoSamlDataRepository;

        /// <summary>
        /// The saml data repository
        /// </summary>
        private readonly ISsoSamlDataRepository _samlDataRepository;

        /// <summary>
        /// The publisher sso URL prefix repository
        /// </summary>
        private readonly IPublisherSsoUrlPrefixRepository _publisherSsoUrlPrefixRepository;

        /// <summary>
        /// The company sso repository
        /// </summary>
        private readonly ICompanySsoRepository _companySsoRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoDependencyRemoverUnitOfWork"/> class.
        /// </summary>
        /// <param name="publisherSsoUrlPrefixRepository">The publisher sso URL prefix repository.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        /// <param name="samlDataRepository">The saml data repository.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        public PublisherSsoDependencyRemoverUnitOfWork(IPublisherSsoUrlPrefixRepository publisherSsoUrlPrefixRepository, ICompanySsoSamlDataRepository companySsoSamlDataRepository, ISsoSamlDataRepository samlDataRepository, ICompanySsoRepository companySsoRepository)
        {
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            _samlDataRepository = samlDataRepository;
            _companySsoRepository = companySsoRepository;
            _publisherSsoUrlPrefixRepository = publisherSsoUrlPrefixRepository;
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets the company sso saml data repository.
        /// </summary>
        /// <value>
        /// The company sso saml data repository.
        /// </value>
        public ICompanySsoSamlDataRepository CompanySsoSamlDataRepository
        {
            get { return _companySsoSamlDataRepository; }
        }

        /// <summary>
        /// Gets the saml data repository.
        /// </summary>
        /// <value>
        /// The saml data repository.
        /// </value>
        public ISsoSamlDataRepository SamlDataRepository
        {
            get { return _samlDataRepository; }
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

        /// <summary>
        /// Gets the company sso repository.
        /// </summary>
        /// <value>
        /// The company sso repository.
        /// </value>
        public ICompanySsoRepository CompanySsoRepository
        {
            get { return _companySsoRepository; }
        }

        #endregion

    }
}
