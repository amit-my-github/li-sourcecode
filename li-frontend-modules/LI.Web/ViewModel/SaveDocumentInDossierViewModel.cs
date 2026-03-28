using LI.Core.Database.Tables;
using LI.Model.BusinessModel.Dossier;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MaximumLengthValue = LI.Core.Database.Tables.Dossier;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Save in dossier view model class
    /// </summary>
    public class SaveDocumentInDossierViewModel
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
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Name)]
        [Display(ResourceType = typeof(TextResources),Name = nameof(TextResources.Name))]
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the dossier remarks.
        /// </summary>
        /// <value>
        /// The dossier remarks.
        /// </value>
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Remarks)]
        public string DossierRemarks { get; set; }
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the currently opened dossier identifier.
        /// </summary>
        /// <value>
        /// The currently opened dossier identifier.
        /// </value>
        public long? CurrentlyOpenedDossierId { get; set; }

        /// <summary>
        /// Gets or sets the existing dossiers.
        /// </summary>
        /// <value>
        /// The existing dossiers.
        /// </value>
        public ExistingDossiersData ExistingDossiers { get; set; }
        
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is empty dossier.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is empty dossier; otherwise, <c>false</c>.
        /// </value>
        public bool IsEmptyDossier { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier document identifier.
        /// </summary>
        /// <value>
        /// The sub dossier document identifier.
        /// </value>
        public long? SubDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the title of note.
        /// </summary>
        /// <value>
        /// The title of the note.
        /// </value>
        [InputValidation]
        [MaximumLength(DossierNote.Title)]
        [Display(ResourceType = typeof(TextResources), Name =  nameof(TextResources.SaveDocumentInDossierPlaceholderNoteTitle))]
        public string NoteTitle { get; set; }

        /// <summary>
        /// Gets or sets the text of the note.
        /// </summary>
        /// <value>
        /// The text of the note.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SaveDocumentInDossierPlaceholderNoteText))]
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

        /// <summary>
        /// Gets or sets the is call from PHP.
        /// </summary>
        /// <value>
        /// The is call from PHP.
        /// </value>
        public bool? IsCallFromPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is share via link.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is share via link; otherwise, <c>false</c>.
        /// </value>
        public bool IsShareViaLink { get; set; }

        /// <summary>
        /// Gets or sets the existing dossiers summary.
        /// </summary>
        /// <value>
        /// The existing dossiers summary.
        /// </value>
        public ExistingDossiersSummary ExistingDossiersSummary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is call from library viewer.
        /// </summary>
        /// <value>
        /// True, if call from library viewer; Otherwise, false.
        /// </value>
        public bool IsCallFromLibraryViewer { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }
    }
}