using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// SubDossier details response class
    /// </summary>
    public class SubDossierDetailsResponse
    {
        #region Constructor & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierDetailsResponse" /> class.
        /// </summary>
        public SubDossierDetailsResponse()
        {
            SubDossierDetails = new Dictionary<long, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub dossier details.
        /// </summary>
        /// <value>
        /// The sub dossier details.
        /// </value>
        public IDictionary<long, string> SubDossierDetails { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}
