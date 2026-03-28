using LI.Data.Repository.Company;
using LI.Data.Repository.SubSite;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert Preview Unit Of Work Class
    /// </summary>
    public class AlertPreviewUnitOfWork : RepositoryBase, IAlertPreviewUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The site information repository
        /// </summary>
        private readonly ISiteInformationRepository _siteInformationRepository;

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The share alert dept repository
        /// </summary>
        private readonly IShareAlertDeptRepository _shareAlertDeptRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertPreviewUnitOfWork" /> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="siteInformationRepository">The site information repository.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="shareAlertDeptRepository">The share alert dept repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
        public AlertPreviewUnitOfWork(IAlertRepository alertRepository, IAppUserRoleRepository appUserRoleRepository, ISiteInformationRepository siteInformationRepository, IAwarenessSentRepository awarenessSentRepository, ISharedAlertRepository sharedAlertRepository, ICompanyRepository companyRepository, IShareAlertDeptRepository shareAlertDeptRepository, IAppUserRepository appUserRepository)
        {
            _alertRepository = alertRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _siteInformationRepository = siteInformationRepository;
            _awarenessSentRepository = awarenessSentRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _companyRepository = companyRepository;
            _shareAlertDeptRepository = shareAlertDeptRepository;
            _appUserRepository = appUserRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository => _alertRepository;

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository => _appUserRoleRepository;

        /// <summary>
        /// Gets the site information repository.
        /// </summary>
        /// <value>
        /// The site information repository.
        /// </value>
        public ISiteInformationRepository SiteInformationRepository => _siteInformationRepository;

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        public IAwarenessSentRepository AwarenessSentRepository => _awarenessSentRepository;

        /// <summary>
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        public ISharedAlertRepository SharedAlertRepository => _sharedAlertRepository;

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        /// <summary>
        /// Gets the share alert dept repository.
        /// </summary>
        /// <value>
        /// The share alert dept repository.
        /// </value>
        public IShareAlertDeptRepository ShareAlertDeptRepository => _shareAlertDeptRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Sets the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public void SetDatabaseConnectionString(string connectionString)
        {
            AlertRepository.ConnectionString = connectionString;
            AppUserRoleRepository.ConnectionString = connectionString;
            AwarenessSentRepository.ConnectionString = connectionString;
            SharedAlertRepository.ConnectionString = connectionString;
            CompanyRepository.ConnectionString = connectionString;
            AppUserRepository.ConnectionString = connectionString;


        }

        #endregion
    }
}