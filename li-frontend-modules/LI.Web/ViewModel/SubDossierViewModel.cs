using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;
using MaximumLengthValue = LI.Core.Database.Tables.DossierHeader;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Dossier Rename Class
    /// </summary>
    public class SubDossierViewModel
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Name)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.DossierResultsSubDossierRename))]
        public string SubDossierName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is open in add mode.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is open in add mode; otherwise, <c>false</c>.
        /// </value>
        public bool IsOpenInAddMode { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier  identifier.
        /// </summary>
        /// <value>
        /// The sub dossier  identifier.
        /// </value>
        public long SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long DossierDocId { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

    }
}