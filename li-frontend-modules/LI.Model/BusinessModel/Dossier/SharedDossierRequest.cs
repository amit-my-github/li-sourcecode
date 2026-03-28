using System.Collections.Generic;
using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Shared dossier request class
    /// </summary>
    public class SharedDossierRequest
    {

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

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
        /// Gets or sets a value indicating whether [send email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show on public dossier.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show on public dossier; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowOnPublicDossier { get; set; }

        /// <summary>
        /// Gets or sets the sharing data.
        /// </summary>
        /// <value>
        /// The sharing data.
        /// </value>
        public List<User.UserSharingData> SharingList { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is external company sharing.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is external company sharing; otherwise, <c>false</c>.
        /// </value>
        public bool IsExternalCompanySharing { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }
    }
}