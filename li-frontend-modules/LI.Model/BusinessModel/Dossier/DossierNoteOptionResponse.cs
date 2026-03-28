using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier note option response
    /// </summary>
    public class DossierNoteOptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierNoteOptionResponse" /> class.
        /// </summary>
        public DossierNoteOptionResponse()
        {
            DossierNoteOptionResponseMetadata = new List<DossierNoteOptionResponseMetadata>();
            
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier note option response metadata.
        /// </summary>
        /// <value>
        /// The dossier note option response metadata.
        /// </value>
        public ICollection<DossierNoteOptionResponseMetadata> DossierNoteOptionResponseMetadata { get; private set; }
        
        #endregion
    }
}
