using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the i website tour Unit Of Work.
    /// </summary>
    public interface IWebsiteTourUnitOfWork
    {
        #region Properties

        /// <summary>
        /// The alert repository.
        /// </summary>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// The dossier repository.
        /// </summary>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// The homepage dossier repository.
        /// </summary>
        IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// The homepage bronnen repository.
        /// </summary>
        IHomepageBronnenRepository HomepageBronnenRepository { get; }

        /// <summary>
        /// The homepage awareness repository.
        /// </summary>
        IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// The homepage RSS feed repository.
        /// </summary>
        IHomepageRssFeedRepository HomepageRssFeedRepository { get; }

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
