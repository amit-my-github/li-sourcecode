using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Share dossier access view model class
    /// </summary>
    public class ShareDossierAccessViewModel
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets the type of the company access.
        /// </summary>
        /// <value>
        /// The type of the company access.
        /// </value>
        public string CompanyAccessType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is public dossier.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is public dossier; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublicDossier { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to user; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendNotificationEmailToUser { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is university.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is university; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniversity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is government company.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is government company; otherwise, <c>false</c>.
        /// </value>
        public bool IsGovernmentCompany { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [show partial save message].
        /// </summary>
        /// <value>
        /// <c>true</c> if [show partial save message]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowPartialSaveMessage { get; set; }

        /// <summary>
        /// Gets or sets the sharing list.
        /// </summary>
        /// <value>
        /// The sharing list.
        /// </value>
        public List<UserSharingDataViewModel> SharingList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is email verified.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is email verified; otherwise, <c>false</c>.
        /// </value>
        public bool IsEmailVerified { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [allow external sharing].
        /// </summary>
        /// <value>
        /// <c>true</c> if [allow external sharing]; otherwise, <c>false</c>.
        /// </value>
        public bool? AllowExternalSharing { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SharingDossierEmail))]
        [InputValidation]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is external company sharing.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is external company sharing; otherwise, <c>false</c>.
        /// </value>
        public bool? IsExternalCompanySharing { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

    }
}