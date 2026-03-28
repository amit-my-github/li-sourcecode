using System;

namespace LI.BusinessLayer.Awareness.Data
{
    /// <summary>
    /// Alert DataRow To Object Model Class
    /// </summary>
    public class AlertDataRowToObjectModel
    {
        #region Properties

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
        public int SharingTypeId { get; set; }
        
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
        /// Gets or sets the email text.
        /// </summary>
        /// <value>
        /// The email text.
        /// </value>
        public string EmailText { get; set; }
        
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ToMe")]
        public string ToMeSharedAsUser { get; set; }

        /// <summary>
        /// Gets or sets the to me shared as department.
        /// </summary>
        /// <value>
        /// The to me shared as department.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ToMe")]
        public string ToMeSharedAsDepartment { get; set; }

        /// <summary>
        /// Gets or sets the company access rights.
        /// </summary>
        /// <value>
        /// The company access rights.
        /// </value>
        public string CompanyAccessRights { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is separate cc.
        /// </summary>
        /// <value>
        /// The is separate cc.
        /// </value>
        public bool IsSeparateCc { get; set; }
     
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
        /// Gets or sets the no alert to owner.
        /// </summary>
        /// <value>
        /// The no alert to owner.
        /// </value>
        public bool NoAlertToOwner { get; set; }
        
        /// <summary>
        /// Gets or sets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        public string SearchInfoXml { get; set; }

        /// <summary>
        /// Gets or sets the total user shared.
        /// </summary>
        /// <value>
        /// The total user shared.
        /// </value>
        public int TotalUserShared { get; set; }

        /// <summary>
        /// Gets or sets the last alert send date.
        /// </summary>
        /// <value>
        /// The last alert send date.
        /// </value>
        public DateTime? LastAlertSendDate { get; set; }

        #endregion
    }
}
