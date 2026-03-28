using LI.Data.Repository.Document;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the sub dossier unit of work.
    /// </summary>
    public interface ISubDossierUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        IDossierDocRepository DossierDocRepository { get; }

        /// <summary>
        /// Gets the dossier header repository.
        /// </summary>
        /// <value>
        /// The dossier header repository.
        /// </value>
        IDossierHeaderRepository DossierHeaderRepository { get; }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository { get; }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// Gets the homepage template dossier repository.
        /// </summary>
        /// <value>
        /// The homepage template dossier repository.
        /// </value>
        IHomepageTemplateDossierRepository HomepageTemplateDossierRepository { get; }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        IDossierNoteRepository DossierNoteRepository { get; }

        /// <summary>
        /// Gets the dossier document tag repository.
        /// </summary>
        /// <value>
        /// The dossier document tag repository.
        /// </value>
        IDossierDocTagRepository DossierDocTagRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the document annotation repository.
        /// </summary>
        /// <value>
        /// The document annotation repository.
        /// </value>
        IDocumentAnnotationRepository DocumentAnnotationRepository { get; }

        #endregion
    }
}
