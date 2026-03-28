using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier document save request
    /// </summary>
    public class DossierDocumentSaveRequest
    {
        /// <summary>
        /// Initializes a new instance of the DossierDocumentSaveRequest class.
        /// </summary>
        public DossierDocumentSaveRequest()
        {
            AttachedNoteIds = new List<long>();
        }

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the dossier remarks.
        /// </summary>
        /// <value>
        /// The dossier remarks.
        /// </value>
        public string DossierRemarks { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the dossier note identifier.
        /// </summary>
        /// <value>
        /// The dossier note identifier.
        /// </value>
        public long DossierNoteId { get; set; }

        /// <summary>
        /// Gets or sets the attached note identifier.
        /// </summary>
        /// <value>
        /// The attached note identifier.
        /// </value>
        public ICollection<long> AttachedNoteIds { get; private set; }

        /// <summary>
        /// Gets or sets the type of the internal dossier.
        /// </summary>
        /// <value>
        /// The type of the internal dossier.
        /// </value>
        public string InternalDossierType { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the dossier header identifier.
        /// </summary>
        /// <value>
        /// The dossier header identifier.
        /// </value>
        public long DossierHeaderId { get; set; }

        #endregion
    }
}
