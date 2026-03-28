using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Document class
    /// </summary>
    public class Document
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the sub title.
        /// </summary>
        /// <value>
        /// The sub title.
        /// </value>
        public string Subtitle { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the original URL.
        /// </summary>
        /// <value>
        /// The original URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string OriginalUrl { get; set; }

        /// <summary>
        /// Gets or sets the special type of document e.g DOCREF, NOTE.
        /// </summary>
        /// <value>
        /// The type of the special.
        /// </value>
        public string SpecialType { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public List<string> Source { get; set; }

        /// <summary>
        /// Gets or sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long? NoteId { get; set; }

        /// <summary>
        /// Gets or sets the is pending note.
        /// </summary>
        /// <value>
        /// The is pending note.
        /// </value>
        public bool? IsPendingNote { get; set; }

        /// <summary>
        /// Gets or sets the attached notes.
        /// </summary>
        /// <value>
        /// The attached notes.
        /// </value>
        public List<DossierNote> AttachedNotes { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? DossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the header data.
        /// </summary>
        /// <value>
        /// The header data.
        /// </value>
        public DossierHeaderData NewsletterHeaderData { get; set; }

        /// <summary>
        /// Gets or sets the is preferred.
        /// </summary>
        /// <value>
        /// The is preferred.
        /// </value>
        public bool? IsPreferred { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier level identifier.
        /// </summary>
        /// <value>
        /// The sub dossier level identifier.
        /// </value>
        public int? SubDossierLevelId { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public System.DateTime? Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier document count.
        /// </summary>
        /// <value>
        /// The sub dossier document count.
        /// </value>
        public int? SubDossierDocumentCount { get; set; }

        /// <summary>
        /// Gets or sets the sorting prority.
        /// </summary>
        /// <value>
        /// The sorting prority.
        /// </value>
        public int? SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the dossier note URL.
        /// </summary>
        /// <value>
        /// The dossier note URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DossierNoteUrl { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the issue number.
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        public string IssueNumber { get; set; }

        /// <summary>
        /// Gets or sets the document title.
        /// </summary>
        /// <value>
        /// The document title.
        /// </value>
        public string DocumentTitle { get; set; }
        
        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public ICollection<string> LawArea { get; set; }

        /// <summary>
        /// Gets or sets the issuing institution.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        public string IssuingInstitution { get; set; }

        /// <summary>
        /// Gets or sets the case number.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        public string CaseNumber { get; set; }

        /// <summary>
        /// Gets or sets the publication number.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public int? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the enactment date.
        /// </summary>
        /// <value>
        /// The enactment date.
        /// </value>
        public int? EnactmentDate { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public int? DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the is book.
        /// </summary>
        /// <value>
        /// The is book.
        /// </value>
        public bool? IsBook { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the note UUID.
        /// </summary>
        /// <value>
        /// The note UUID.
        /// </value>
        public string NoteUuid { get; set; }

    }
}
