using LI.BusinessLayer.Search.Data;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Interface for document criteria provider
    /// </summary>
    public interface IDocumentCriteriaProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        long? SubDossierId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document criteria.
        /// </summary>
        /// <returns>Returns the document criteria (maximum sorting priority and minimum sorting priority).</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DocumentCriteria GetDocumentCriteria();


        /// <summary>
        /// Gets the document criteria for sub dossier.
        /// </summary>
        /// <returns>
        /// Returns the document criteria (maximum sorting priority and minimum sorting priority)
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DocumentCriteria GetDocumentCriteriaForSubDossier();

        #endregion
    }
}