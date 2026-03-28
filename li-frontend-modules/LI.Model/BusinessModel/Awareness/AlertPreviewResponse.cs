using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert preview response class
    /// </summary>
    public class AlertPreviewResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertPreviewResponse" /> class.
        /// </summary>
        public AlertPreviewResponse()
        {
            AdvanceFilters = new List<string>();
            SharedUsers = new List<string>();
            SentAlertsInfo = new List<SentAlert>();
            AlertInfo = new Dictionary<string, ICollection<string>>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        public string AlertName { get; set; }

        /// <summary>
        /// Gets or sets the sharing type identifier.
        /// </summary>
        /// <value>
        /// The sharing type identifier.
        /// </value>
        public string SharingTypeId { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.  (Type like Prive,Sectie/afdeling)
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public string SharingType { get; set; }

        /// <summary>
        /// Gets or sets the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the frequency.
        /// </summary>
        /// <value>
        /// The frequency.
        /// </value>
        public string Frequency { get; set; }

        /// <summary>
        /// Gets or sets the total mail sent.
        /// </summary>
        /// <value>
        /// The total mail sent.
        /// </value>
        public int TotalMailSent { get; set; }

        /// <summary>
        /// Gets or sets the is send alert email.
        /// </summary>
        /// <value>
        /// The is send alert email.
        /// </value>
        public bool IsSendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets the owner user identifier.
        /// </summary>
        /// <value>
        /// The owner user identifier.
        /// </value>
        public int OwnerUserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the is editable note.
        /// </summary>
        /// <value>
        /// The is editable note.
        /// </value>
        public bool IsEditableNote { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<string>> AlertInfo { get; private set; }

        /// <summary>
        /// Gets or sets the is subscribed for email.
        /// </summary>
        /// <value>
        /// The is subscribed for email.
        /// </value>
        public bool? IsSubscribedForEmail { get; set; }

        /// <summary>
        /// Gets or sets the show change owner.
        /// </summary>
        /// <value>
        /// The show change owner.
        /// </value>
        public bool ShowChangeOwner { get; set; }

        /// <summary>
        /// Gets or sets the shared users.
        /// </summary>
        /// <value>
        /// The shared users.
        /// </value>
        public ICollection<string> SharedUsers { get; private set; }

        /// <summary>
        /// Gets or sets the last alert send date.
        /// </summary>
        /// <value>
        /// The last alert send date.
        /// </value>
        public DateTime? LastAlertSendDate { get; set; }

        /// <summary>
        /// Gets or sets the show separate cc message.
        /// </summary>
        /// <value>
        /// The show separate cc message.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Cc")]
        public bool? ShowSeparateCcMessage { get; set; }

        /// <summary>
        /// Gets or sets the total user shared.
        /// </summary>
        /// <value>
        /// The total user shared.
        /// </value>
        public int TotalUserShared { get; set; }

        /// <summary>
        /// Gets or sets the total department shared.
        /// </summary>
        /// <value>
        /// The total department shared.
        /// </value>
        public int TotalDepartmentShared { get; set; }

        /// <summary>
        /// Gets or sets to me shared as user.
        /// </summary>
        /// <value>
        /// To me shared as user.
        /// </value>
        public string TomeSharedAsUser { get; set; }

        /// <summary>
        /// Gets or sets the to me shared as department.
        /// </summary>
        /// <value>
        /// The to me shared as department.
        /// </value>
        public string TomeSharedAsDepartment { get; set; }

        /// <summary>
        /// Gets or sets the company access rights.
        /// </summary>
        /// <value>
        /// The company access rights.
        /// </value>
        public string CompanyAccessRights { get; set; }

        /// <summary>
        /// Gets or sets the last view identifier.
        /// </summary>
        /// <value>
        /// The last view identifier.
        /// </value>
        public string LastViewId { get; set; }

        /// <summary>
        /// Gets or sets the show edit tag.
        /// </summary>
        /// <value>
        /// The show edit tag.
        /// </value>
        public bool ShowEditTag { get; set; }

        /// <summary>
        /// Gets or sets the show email on off.
        /// </summary>
        /// <value>
        /// The show email on off.
        /// </value>
        public bool ShowEmailOnOff { get; set; }

        /// <summary>
        /// Gets or sets the show all results.
        /// </summary>
        /// <value>
        /// The show all results.
        /// </value>
        public bool ShowAllResults { get; set; }

        /// <summary>
        /// Gets or sets the show new results.
        /// </summary>
        /// <value>
        /// The show new results.
        /// </value>
        public bool ShowNewResults { get; set; }
        
        /// <summary>
        /// Gets or sets the show change search link.
        /// </summary>
        /// <value>
        /// The show change search link.
        /// </value>
        public bool ShowChangeSearchLink { get; set; }

        /// <summary>
        /// Gets or sets the show alert on homepage.
        /// </summary>
        /// <value>
        /// The show alert on homepage.
        /// </value>
        public bool ShowAlertOnHomepage { get; set; }

        /// <summary>
        /// Gets or sets the show delete alert link.
        /// </summary>
        /// <value>
        /// The show delete alert link.
        /// </value>
        public bool ShowDeleteAlertLink { get; set; }

        /// <summary>
        /// Gets or sets the is shared alert.
        /// </summary>
        /// <value>
        /// The is shared alert.
        /// </value>
        public bool IsSharedAlert { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the shared user count with another company.
        /// </summary>
        /// <value>
        /// The shared user count with another company.
        /// </value>
        public int SharedUserCountWithAnotherCompany { get; set; }

        /// <summary>
        /// Gets or sets the show more link.
        /// </summary>
        /// <value>
        /// The show more link.
        /// </value>
        public bool ShowMoreLink { get; set; }

        /// <summary>
        /// Gets or sets the name of the site.
        /// </summary>
        /// <value>
        /// The name of the site.
        /// </value>
        public string SiteName { get; set; }

        /// <summary>
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        public DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date modified.
        /// </summary>
        /// <value>
        /// The date modified.
        /// </value>
        public DateTime? DateModified { get; set; }

        /// <summary>
        /// Gets or sets the sent alerts.
        /// </summary>
        /// <value>
        /// The sent alerts.
        /// </value>
        public ICollection<SentAlert> SentAlertsInfo { get; private set; }

        /// <summary>
        /// Gets or sets the alert tags.
        /// </summary>
        /// <value>
        /// The alert tags.
        /// </value>
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets the no alert to owner.
        /// </summary>
        /// <value>
        /// The no alert to owner.
        /// </value>
        public bool NoAlertToOwner { get; set; }

        /// <summary>
        /// Gets or sets the advance filters.
        /// </summary>
        /// <value>
        /// The advance filters.
        /// </value>
        public ICollection<string> AdvanceFilters { get; private set; }

        /// <summary>
        /// Gets or sets the total awareness sent.
        /// </summary>
        /// <value>
        /// The total awareness sent.
        /// </value>
        public int TotalAwarenessSent { get; set; }

        #endregion
    }
}
