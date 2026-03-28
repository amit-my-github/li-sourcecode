using LI.Data.Repository.AccessCode;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer segment unit of work class
    /// </summary>
    public class ReportUnitOfWork: IReportUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The customer segment repository
        /// </summary>
        private readonly ICustomerSegmentRepository _customerSegmentRepository;

        /// <summary>
        /// The customer segment unit repository
        /// </summary>
        private readonly ICustomerSegmentUnitRepository _customerSegmentUnitRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructor & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportUnitOfWork"/> class.
        /// </summary>
        /// <param name="customerSegmentRepository">The customer segment repository.</param>
        /// <param name="customerSegmentUnitRepository">The customer segment unit repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public ReportUnitOfWork(ICustomerSegmentRepository customerSegmentRepository, ICustomerSegmentUnitRepository customerSegmentUnitRepository, IAccessCodeRepository accessCodeRepository, IAppUserRoleRepository appUserRoleRepository)
        {
            _customerSegmentRepository = customerSegmentRepository;
            _customerSegmentUnitRepository = customerSegmentUnitRepository;
            _accessCodeRepository = accessCodeRepository;
            _appUserRoleRepository = appUserRoleRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the customer segment repository.
        /// </summary>
        /// <value>
        /// The customer segment repository.
        /// </value>
        public ICustomerSegmentRepository CustomerSegmentRepository => _customerSegmentRepository;

        /// <summary>
        /// Gets the customer segment unit repository.
        /// </summary>
        /// <value>
        /// The customer segment unit repository.
        /// </value>
        public ICustomerSegmentUnitRepository CustomerSegmentUnitRepository => _customerSegmentUnitRepository;

        /// <summary>
        /// Gets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        public IAccessCodeRepository AccessCodeRepository => _accessCodeRepository;

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository => _appUserRoleRepository;

        #endregion
    }
}
