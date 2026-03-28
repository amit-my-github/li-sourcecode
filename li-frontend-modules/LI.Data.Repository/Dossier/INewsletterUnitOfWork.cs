using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using IAppUserRepository = LI.Data.Repository.User.IAppUserRepository;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for newsletter unit of work
    /// </summary>
    public interface INewsletterUnitOfWork
    {
        #region Properties

        /// <summary>
        /// The dossier repository
        /// </summary>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// The newsletter recipient repository
        /// </summary>
        INewsletterRecipientRepository NewsletterRecipientRepository { get; }

        /// <summary>
        /// The application user repository
        /// </summary>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        IDossierDocRepository DossierDocRepository { get; }

        /// <summary>
        /// Gets the newsletter external recipient repository.
        /// </summary>
        /// <value>
        /// The newsletter external recipient repository.
        /// </value>
        INewsletterExternalRecipientRepository NewsletterExternalRecipientRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        IDossierNoteRepository DossierNoteRepository { get; }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository { get; }

        /// <summary>
        /// Gets the newsletter recipient dept repository.
        /// </summary>
        /// <value>
        /// The newsletter recipient dept repository.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
        INewsletterRecipientDeptRepository NewsletterRecipientDeptRepository { get; }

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