using LI.Model.BusinessModel.Search;
using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Dossier search information class
    /// </summary>
    public class DossierSearchInformation
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierSearchInformation"/> class.
        /// </summary>
        public DossierSearchInformation()
        {
            AttachedNotes = new List<DossierNote>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document visibility.
        /// </summary>
        /// <value>
        /// The document visibility.
        /// </value>
        public string DocumentVisibility { get; set; }

        /// <summary>
        /// Gets or sets the dossier sorting priority.
        /// </summary>
        /// <value>
        /// The dossier sorting priority.
        /// </value>
        public int? DossierSortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the note UUID.
        /// </summary>
        /// <value>
        /// The note UUID.
        /// </value>
        public string NoteUuid { get; set; }

        /// <summary>
        /// Gets or sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long? NoteId { get; set; }

        /// <summary>
        /// Gets or sets the note date updated.
        /// </summary>
        /// <value>
        /// The note date updated.
        /// </value>
        public DateTime? NoteDateUpdated { get; set; }

        /// <summary>
        /// Gets or sets the dossier note URL.
        /// </summary>
        /// <value>
        /// The dossier note URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DossierNoteUrl { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier (mapped to DossierDocId).
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? DossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the document added date.
        /// </summary>
        /// <value>
        /// The document added date.
        /// </value>
        public DateTime? DocumentAddedDate { get; set; }

        /// <summary>
        /// Gets or sets the linked alert count.
        /// </summary>
        /// <value>
        /// The linked alert count.
        /// </value>
        public int? LinkedAlertCount { get; set; }

        /// <summary>
        /// Gets the attached notes.
        /// </summary>
        /// <value>
        /// The attached notes.
        /// </value>
        public ICollection<DossierNote> AttachedNotes { get; private set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier level identifier.
        /// </summary>
        /// <value>
        /// The sub dossier level identifier.
        /// </value>
        public int? SubDossierLevelId { get; set; }

        /// <summary>
        /// Gets or sets the newsletter new result count.
        /// </summary>
        /// <value>
        /// The newsletter new result count.
        /// </value>
        public long? NewsletterNewResultCount { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pending note.
        /// </summary>
        /// <value>
        /// True, if is pending note; otherwise, False.
        /// </value>
        public bool IsPendingNote { get; set; }

        #endregion
    }
}
