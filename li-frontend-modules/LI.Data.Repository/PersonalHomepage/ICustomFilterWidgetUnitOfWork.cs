using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for the custom filter widget unit of work.
    /// </summary>
    public interface ICustomFilterWidgetUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// Gets the share pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The share pre selection profiles repository.
        /// </value>
        ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the share pre selection profile department repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile department repository.
        /// </value>
        ISharePreSelectionProfileDepartmentRepository SharePreSelectionProfileDepartmentRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        #endregion
    }
}
