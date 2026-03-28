using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the source option Unit Of Work.
    /// </summary>
    public interface ISourceOptionUnitOfWork
    {
        #region Properties

        /// <summary>
        /// The dossier repository.
        /// </summary>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// The homepage bronnen repository.
        /// </summary>
        IHomepageBronnenRepository HomepageBronnenRepository { get; }

        /// <summary>
        /// The company repository.
        /// </summary>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the document bookmark repository.
        /// </summary>
        /// <value>
        /// The document bookmark repository.
        /// </value>
        IDocumentBookmarkRepository DocumentBookmarkRepository { get; }

        /// <summary>
        /// Gets the homepage library catalog repository.
        /// </summary>
        /// <value>
        /// The homepage library catalog repository.
        /// </value>
        IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository { get; }

        #endregion
    }
}
