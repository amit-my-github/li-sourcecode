using LI.Web.Core.Annotations;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using MaximumLengthValue = LI.Core.Database.Tables.DossierNote;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Dossier Note View Model Class
    /// </summary>
    public class DossierNoteViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the title of note.
        /// </summary>
        /// <value>
        /// The title of the note.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Title)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Title))]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the text of the note.
        /// </summary>
        /// <value>
        /// The text of the note.
        /// </value>
        [AllowHtml]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Note))]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the additional text.
        /// </summary>
        /// <value>
        /// The additional text.
        /// </value>
        public string AdditionalText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is public
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is public; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublic { get; set; }
        
        /// <summary>
        /// Gets or sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long? NoteId { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier. 
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? DossierDocumentId { get; set; }

        /// <summary>
        /// Gets or Sets the  sub dossier document identifier
        /// </summary>
        /// <value>
        /// The sub  dossier document identifier.
        /// </value>
        public long? SubDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the mode of the dossier note action.
        /// </summary>
        public DossierNoteAction Mode { get; set; }
        
        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the author.
        /// </summary>
        /// <value>
        /// The author.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Authors))]
        [MaximumLength(MaximumLengthValue.Authors)]
        [InputValidation]
        public string Authors { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.PublicationDate))]
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the link.
        /// </summary>
        /// <value>
        /// The link.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Url)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.DossierNoteUrl))]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is owner.
        /// </summary>
        /// <value>
        ///  True if login user is owner otherwise false
        /// </value>
        public bool IsOwner { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is share via link.
        /// </summary>
        /// <value>
        /// True if share via link request otherwise false
        /// </value>
        public bool IsShareViaLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document annotation dossier note edit request.
        /// </summary>
        /// <value>
        /// True, if it is document annotation dossier note edit request; otherwise, false.
        /// </value>
        public bool IsDocumentAnnotationDossierNoteEditRequest { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is call from library viewer.
        /// </summary>
        /// <value>
        /// True, if call from library viewer; Otherwise, false.
        /// </value>
        public bool IsCallFromLibraryViewer { get; set; }

        #endregion
    }
}