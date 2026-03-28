using LI.Model.BusinessModel.Documents;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier result option response
    /// </summary>
    public class DossierResultOptionResponse
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the document option response.
        /// </summary>
        /// <value>
        /// The document option response.
        /// </value>
        public DocumentOptionResponse DocumentOptionResponse { get; set; }

        /// <summary>
        /// Gets or sets the dossier note option response.
        /// </summary>
        /// <value>
        /// The dossier note option response.
        /// </value>
        public DossierNoteOptionResponse DossierNoteOptionResponse { get; set; }

        #endregion
    }
}
