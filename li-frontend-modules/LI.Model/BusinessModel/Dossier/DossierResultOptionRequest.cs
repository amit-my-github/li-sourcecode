using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier result option request
    /// </summary>
    public class DossierResultOptionRequest
    {
        #region Constructors & Finalizers 

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierResultOptionRequest"/> class.
        /// </summary>
        public DossierResultOptionRequest()
        {
            Documents = new List<DocumentOptionRequestMetadata>();
            DossierNoteIds = new List<long>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }
        
        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<DocumentOptionRequestMetadata> Documents { get; private set; }

        /// <summary>
        /// Gets or sets the dossier note ids.
        /// </summary>
        /// <value>
        /// The dossier note ids.
        /// </value>
        public ICollection<long> DossierNoteIds { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show move option.
        /// </summary>
        /// <value>
        ///   true if this instance is show move option otherwise false
        /// </value>
        public bool IsShowMoveOption { get; set; }

        #endregion
    }
}
