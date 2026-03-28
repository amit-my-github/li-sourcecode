using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{

    /// <summary>
    /// Interface for the dossier collection handler.
    /// </summary>
    public interface IDossierCollectionHandler : IBusinessBase
    {
        /// <summary>
        /// Checks the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// return true when dossier is collection type otherwise false
        /// </returns>
        bool IsDossierCollectionType(long dossierId);

        /// <summary>
        /// Gets the source from solr.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns List of sources
        /// </returns>
        List<string> GetSources(long dossierId);

        /// <summary>
        /// Determines whether dossier has catalog document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if dossier has catalog document; otherwise, <c>false</c>.
        /// </returns>
        bool HasCatalogDocument(long dossierId);
    }
}