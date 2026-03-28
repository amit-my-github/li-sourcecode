using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Save document in dossier request class
    /// </summary>
    public class SaveDocumentInDossierRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public List<DossierDocument> DossierDocuments { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the currently opened dossier identifier.
        /// </summary>
        /// <value>
        /// The currently opened dossier identifier.
        /// </value>
        public long? CurrentlyOpenedDossierId { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the dossier remarks.
        /// </summary>
        /// <value>
        /// The dossier remarks.
        /// </value>
        public string DossierRemarks { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// Gets or sets the sub dossier document identifier.
        /// </summary>
        /// <value>
        /// The sub dossier document identifier.
        /// </value>
        public long? SubDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the note title.
        /// </summary>
        /// <value>
        /// The note title.
        /// </value>
        public string NoteTitle { get; set; }

        /// <summary>
        /// Gets or sets the note text.
        /// </summary>
        /// <value>
        /// The note text.
        /// </value>
        public string NoteText { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        public string UserEmail { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { set; get; }

        /// <summary>
        /// Gets or sets the currently opened sub dossier document identifier.
        /// </summary>
        /// <value>
        /// The currently opened sub dossier document identifier.
        /// </value>
        public long? CurrentlyOpenedSubDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }
    }
}