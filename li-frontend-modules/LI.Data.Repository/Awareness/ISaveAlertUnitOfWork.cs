using LI.Data.Repository.Dossier;
using LI.Data.Repository.Language;
using LI.Data.Repository.PersonalHomepage;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Save alert unity of work
    /// </summary>
    public interface ISaveAlertUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the alert pre selection profile mapping repository.
        /// </summary>
        /// <value>
        /// The alert pre selection profile mapping repository.
        /// </value>
        IAlertPreSelectionProfileMappingRepository AlertPreSelectionProfileMappingRepository { get; }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository { get; }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the language repository.
        /// </summary>
        /// <value>
        /// The language repository.
        /// </value>
        ILanguageRepository LanguageRepository { get; }

        #endregion

    }
}