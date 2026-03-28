using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Custom filter widget unit of work class
    /// </summary>
    public class CustomFilterWidgetUnitOfWork : ICustomFilterWidgetUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterWidgetUnitOfWork" /> class.
        /// </summary>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="sharePreSelectionProfilesRepository">The share pre selection profiles repository.</param>
        /// <param name="sharePreSelectionProfileDepartmentRepository">The share pre selection profile department repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public CustomFilterWidgetUnitOfWork(IPreSelectionProfilesRepository preSelectionProfilesRepository, IHomepageAwarenessRepository homepageAwarenessRepository, ISharePreSelectionProfilesRepository sharePreSelectionProfilesRepository, ISharePreSelectionProfileDepartmentRepository sharePreSelectionProfileDepartmentRepository, IUserPreferencesRepository userPreferencesRepository, IAppUserRepository appUserRepository)
        {
            PreSelectionProfilesRepository = preSelectionProfilesRepository;
            HomepageAwarenessRepository = homepageAwarenessRepository;
            SharePreSelectionProfilesRepository = sharePreSelectionProfilesRepository;
            SharePreSelectionProfileDepartmentRepository = sharePreSelectionProfileDepartmentRepository;
            UserPreferencesRepository = userPreferencesRepository;
            AppUserRepository = appUserRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        public IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        public IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// Gets the share pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The share pre selection profiles repository.
        /// </value>
        public ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the share pre selection profile department repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile department repository.
        /// </value>
        public ISharePreSelectionProfileDepartmentRepository SharePreSelectionProfileDepartmentRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository { get; }

        #endregion
    }
}
