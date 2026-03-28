using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Save shared dossier response class
    /// </summary>
    public class SaveSharedDossierResponse
    {

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sharing change.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is sharing change; otherwise, <c>false</c>.
        /// </value>
        public bool IsSharingChange { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
        
        /// <summary>
        /// Gets or sets the send sharing assigned notification email.
        /// </summary>
        /// <value>
        /// The send sharing assigned notification email.
        /// </value>
        public SendSharingAssignedNotificationEmail SendSharingAssignedNotificationEmail { get; set; }

        /// <summary>
        /// Gets or sets the send sharing removed notification email.
        /// </summary>
        /// <value>
        /// The send sharing removed notification email.
        /// </value>
        public SendSharingRemovedNotificationEmail SendSharingRemovedNotificationEmail { get; set; }


        /// <summary>
        /// Gets or sets the externalcompany dossier sharing information.
        /// </summary>
        /// <value>
        /// The externalcompany dossier sharing information.
        /// </value>
        public ExternalCompanyDossierSharing ExternalCompanyDossierSharingInfo { get; set; }

        /// <summary>
        /// Gets or sets the sharing data.
        /// </summary>
        /// <value>
        /// The sharing data.
        /// </value>
        public List<User.UserSharingData> SharingList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is external company sharing.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is external company sharing; otherwise, <c>false</c>.
        /// </value>
        public bool IsExternalCompanySharing { get; set; } 




        
    }
}