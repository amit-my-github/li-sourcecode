using System.Collections.Generic;
using LI.Web.Model;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Dossier Note Preview Response View Model
    /// </summary>
    public class DossierNotePreviewResponseViewModel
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
        public string DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the date modified.
        /// </summary>
        /// <value>
        /// The date modified.
        /// </value>
        public string DateModified { get; set; }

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
        public List<KeyValuePair> Tags { get; set; }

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
        /// Gets or sets the tag link display limit.
        /// </summary>
        /// <value>
        /// The tag link display limit.
        /// </value>
        public int TagLinkDisplayLimit { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is display more tag link.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is display more tag link; otherwise, <c>false</c>.
        /// </value>
        public bool IsDisplayMoreTagLink { get; set; }

        /// <summary>
        /// Gets or sets the url.
        /// </summary>
        /// <value>
        /// The url.
        /// </value>       
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the dossier note permalink URL.
        /// </summary>
        /// <value>
        /// The url
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DossierNotePermalinkUrl { get; set; }
        
    }
}