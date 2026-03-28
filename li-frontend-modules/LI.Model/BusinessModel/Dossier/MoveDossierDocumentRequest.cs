using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Move dossier document request class
    /// </summary>
    public class MoveDossierDocumentRequest
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveDossierDocumentRequest"/> class.
        /// </summary>
        public MoveDossierDocumentRequest()
        {
            Documents = new List<MoveDossierDocument>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the type of the special.
        /// </summary>
        /// <value>
        /// The type of the special.
        /// </value>
        public string SpecialType { get; set; }

        /// <summary>
        /// Gets or sets the selected header identifier.
        /// </summary>
        /// <value>
        /// The selected header identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? SubDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the documents identifier.
        /// </summary>
        /// <value>
        /// The documents identifier.
        /// </value>
        public ICollection<MoveDossierDocument> Documents { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is top level.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is top level; otherwise, <c>false</c>.
        /// </value>
        public bool IsTopLevel { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion
    }
}