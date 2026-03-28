using LI.Data.Repository.Awareness;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Custom filter adjustment unit of work class.
    /// </summary>
    public class CustomFilterAdjustmentUnitOfWork : ICustomFilterAdjustmentUnitOfWork
    {

        #region Member variables
        
        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The share preselection profiles repository
        /// </summary>
        private readonly ISharePreSelectionProfilesRepository _sharePreSelectionProfilesRepository;

        /// <summary>
        /// The share preselection profile dept repository
        /// </summary>
        private readonly ISharePreSelectionProfileDepartmentRepository _sharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The pre selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository
        {
            get { return _alertRepository; }
        }

        /// <summary>
        /// Gets the share preselection profiles repository.
        /// </summary>
        /// <value>
        /// The share preselection profiles repository.
        /// </value>
        public ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository
        {
            get { return _sharePreSelectionProfilesRepository; }
        }

        /// <summary>
        /// Gets the share preselection profile department repository.
        /// </summary>
        /// <value>
        /// The share preselection profile department repository.
        /// </value>
        public ISharePreSelectionProfileDepartmentRepository SharePreSelectionProfileDepartmentRepository
        {
            get { return _sharePreSelectionProfileDepartmentRepository; }
        }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        public IPreSelectionProfilesRepository PreSelectionProfilesRepository
        {
            get { return _preSelectionProfilesRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterAdjustmentUnitOfWork" /> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sharePreSelectionProfilesRepository">The share pre selection profiles repository.</param>
        /// <param name="sharePreSelectionProfileDepartmentRepository">The share pre selection profile department repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        public CustomFilterAdjustmentUnitOfWork(IAlertRepository alertRepository, ISharePreSelectionProfilesRepository sharePreSelectionProfilesRepository, ISharePreSelectionProfileDepartmentRepository sharePreSelectionProfileDepartmentRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository)
        {
            _alertRepository = alertRepository;
            _sharePreSelectionProfilesRepository = sharePreSelectionProfilesRepository;
            _sharePreSelectionProfileDepartmentRepository = sharePreSelectionProfileDepartmentRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
        }

        #endregion
    }
}
