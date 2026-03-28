using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the dossier management unit of work.
    /// </summary>
    public interface IDeleteDossierManagerUnitOfWork
    {
       
        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// Gets the shared dossier repository.
        /// </summary>
        /// <value>
        /// The shared dossier repository.
        /// </value>
        ISharedDossierRepository SharedDossierRepository { get; }

        /// <summary>
        /// Gets the homepage template dossier repository.
        /// </summary>
        /// <value>
        /// The homepage template dossier repository.
        /// </value>
        IHomepageTemplateDossierRepository HomepageTemplateDossierRepository { get; }

        /// <summary>
        /// Gets the dossier tag mapping repository.
        /// </summary>
        /// <value>
        /// The dossier tag mapping repository.
        /// </value>
        IDossierTagMappingRepository DossierTagMappingRepository { get; }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository { get; }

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

    }
}
