using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier option response class
    /// </summary>
    public class DossierOptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOptionResponse"/> class.
        /// </summary>
        public DossierOptionResponse()
        {
            DossierOptionResponseMetadata = new List<DossierOptionResponseMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the dossier option response metadata.
        /// </summary>
        /// <value>
        /// The dossier option response metadata.
        /// </value>
        public ICollection<DossierOptionResponseMetadata> DossierOptionResponseMetadata { get; private set; }

        #endregion
    }
}
