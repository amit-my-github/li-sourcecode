using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Tag Document View Model Class.
    /// </summary>
    public class TagDocumentViewModel
    {
        /// <summary>
        /// Gets or Sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the selected dossiers identifier
        /// </summary>
        /// <value>
        /// The dossiers identifier
        /// </value>
        public List<string> DocumentsId { get; set; }

        /// <summary>
        /// Gets or Sets the new tags. 
        /// </summary>
        /// <value>
        /// The New Tags.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TagLabelNewTag))]
        [InputValidation]
        public string NewTags { get; set; }

        /// <summary>
        /// Gets or Sets the Title of the selected document.
        /// </summary>
        /// <value>
        /// The title of selected document.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Title))]
        public string DocumentTitle { get; set; }

        /// <summary>
        /// Gets or Sets the existing tag items.
        /// </summary>
        /// <value>
        /// The existing tag items.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TagDocumentCurrentTags))]
        public List<TristateCheckBox> ExistingTagItems { get; set; }

        /// <summary>
        /// Gets or Sets the other tag items
        /// </summary>
        /// <value>
        /// The other tag items.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TagDocumentOtherTags))]
        public List<TristateCheckBox> OtherTagItems { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or Sets front end action message view model
        /// </summary>
        /// <value>
        /// Front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

    }
}