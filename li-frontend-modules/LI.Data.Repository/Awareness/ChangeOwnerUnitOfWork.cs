namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Change owner unit of work class
    /// </summary>
    public class ChangeOwnerUnitOfWork : IChangeOwnerUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The preselection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The share preselection profile repository
        /// </summary>
        private readonly ISharePreSelectionProfileRepository _sharePreSelectionProfileRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeOwnerUnitOfWork" /> class.
        /// </summary>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="sharePreSelectionProfileRepository">The share pre selection profile repository.</param>
        public ChangeOwnerUnitOfWork(IPreSelectionProfilesRepository preSelectionProfilesRepository, ISharePreSelectionProfileRepository sharePreSelectionProfileRepository)
        {
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _sharePreSelectionProfileRepository = sharePreSelectionProfileRepository;
        }

        #endregion

        #region Properties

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

        /// <summary>
        /// Gets the share pre selection profile repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile repository.
        /// </value>
        public ISharePreSelectionProfileRepository SharePreSelectionProfileRepository
        {
            get { return _sharePreSelectionProfileRepository; }
        }

        #endregion
    }
}