using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;
using MaximumLengthValue = LI.Core.Database.Tables.Dossier;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// View Model to Edit the Dossier/Owner of Dossier
    /// </summary>
    public class EditDossierViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or Sets the dossier Id of selected dossier.
        /// </summary>
        /// <value>
        /// The dossier Id.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or Sets the Name of the selected dossier.
        /// </summary>
        /// <value>
        /// The dossier Name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Name)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets the Remarks of  the selected dossier.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        [MaximumLength(MaximumLengthValue.Remarks)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Note))]
        [InputValidation]
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get;  set; }

        /// <summary>
        /// Gets or sets the owner identifier.
        /// </summary>
        /// <value>
        /// The owner identifier.
        /// </value>
        public int OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        #endregion
    }
}