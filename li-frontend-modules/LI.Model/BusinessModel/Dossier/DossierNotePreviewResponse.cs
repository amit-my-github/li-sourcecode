using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier note preview response class
    /// </summary>
    public class DossierNotePreviewResponse
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the date modified.
        /// </summary>
        /// <value>
        /// The date modified.
        /// </value>
        public DateTime? DateModified { get; set; }

        /// <summary>
        /// Gets or sets the dossier note added by.
        /// </summary>
        /// <value>
        /// The dossier note added by.
        /// </value>
        public string DossierNoteAddedBy { get; set; }

        /// <summary>
        /// Gets or sets the last modified by user.
        /// </summary>
        /// <value>
        /// The last modified by user.
        /// </value>
        public string LastModifiedByUser { get; set; }

        /// <summary>
        /// Gets or sets the dossier note user identifier.
        /// </summary>
        /// <value>
        /// The dossier note user identifier.
        /// </value>
        public int DossierNoteUserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is public note.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is public note; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublicNote { get; set; }
        
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>
        /// The unique identifier.
        /// </value>
        public string UniqueId { get; set; }

        /// <summary>
        /// Gets or sets the dossier document document identifier.
        /// </summary>
        /// <value>
        /// The dossier document document identifier.
        /// </value>
        public string DossierDocDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        public List<string> Tags { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? DossierDocId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the authorization status.
        /// </summary>
        /// <value>
        /// The authorization status.
        /// </value>
        public string AuthorizationStatus { get; set; }

        /// <summary>
        /// Gets or sets the url.
        /// </summary>
        /// <value>
        /// The url.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }
    }
}
