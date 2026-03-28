using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier preview response class
    /// </summary>
    public class DossierPreviewResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Constructor for Document visited request
        /// </summary>
        public DossierPreviewResponse()
        {
            SharedUsers = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the dossier user identifier.
        /// </summary>
        /// <value>
        /// The dossier user identifier.
        /// </value>
        public int DossierUserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether show change owner.
        /// </summary>
        /// <value>
        /// True, if is show change owner otherwise false.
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
        /// Gets or sets a value indicating whether show tag link.
        /// </summary>
        /// <value>
        /// True, if is show tag link otherwise false.
        /// </value>
        public bool ShowTagLink { get; set; }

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ToMe")]
        public string ToMeSharedAsUser { get; set; }

        /// <summary>
        /// Gets or sets to me shared as department.
        /// </summary>
        /// <value>
        /// To me shared as department.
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
        /// Gets or sets the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is external dossier.
        /// </summary>
        /// <value>
        ///True if this instance is external dossier; otherwise, false.
        /// </value>
        public bool IsExternalDossier { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [show public dossier link].
        /// </summary>
        /// <value>
        /// True if show public dossier link otherwise, false.
        /// </value>
        public bool ShowPublicDossierLink { get; set; }
        
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [show more link].
        /// </summary>
        /// <value>
        /// True, if show more link otherwise false.
        /// </value>
        public bool ShowMoreLink { get; set; }

        /// <summary>
        /// Gets or sets the shared user count with another company.
        /// </summary>
        /// <value>
        /// The shared user count with another company.
        /// </value>
        public int SharedUserCountWithAnotherCompany { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is external company sharing.
        /// </summary>
        /// <value>
        /// True, if this instance is external company sharing; otherwise, false.
        /// </value>
        public bool IsExternalCompanySharing { get; set; }

        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        public long? ParentNewsletterId { get; set; }

        /// <summary>
        /// Gets or sets the archive owner.
        /// </summary>
        /// <value>
        /// The archive owner.
        /// </value>
        public string ArchiveOwner { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is public dossier.
        /// </summary>
        /// <value>
        /// True, if this instance is public dossier; otherwise, false.
        /// </value>
        public bool IsPublicDossier { get; set; }

        /// <summary>
        /// Gets or sets the last change date.
        /// </summary>
        /// <value>
        /// The last change date.
        /// </value>
        public DateTime? LastChangeDate { get; set; }

        /// <summary>
        /// Gets or sets the news letter sent on.
        /// </summary>
        /// <value>
        /// The news letter sent on.
        /// </value>
        public DateTime? LastNewsletterSentDate { get; set; }

        #endregion
    }
}
