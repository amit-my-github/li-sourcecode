using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Sub dossier preview request class
    /// </summary>
    public class SubDossierPreviewRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierPreviewRequest"/> class.
        /// </summary>
        public SubDossierPreviewRequest()
        {
            Filters = new List<string>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the sub dossier document identifier.
        /// </summary>
        /// <value>
        /// The sub dossier document identifier.
        /// </value>
        public long SubDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }
        
        #endregion
    }
}
