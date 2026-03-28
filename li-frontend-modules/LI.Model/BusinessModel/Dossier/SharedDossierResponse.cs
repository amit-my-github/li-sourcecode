using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Shared dossier response class
    /// </summary>
    public class SharedDossierResponse
    {

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public SharedDossierResponse()
        {
           SharingList = new List<UserSharingData>();
        }

        #endregion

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
        /// Gets or sets a value indicating whether [send email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendEmail { get; set; }

        /// <summary>
        /// Gets or sets the sharing data.
        /// </summary>
        /// <value>
        /// The sharing data.
        /// </value>
        public ICollection<UserSharingData> SharingList { get; private set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>
        /// The remark.
        /// </value>
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show on public dossier.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show on public dossier; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowOnPublicDossier { get; set; }
        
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
        /// Gets or sets a value indicating whether allow external sharing or not.
        /// </summary>
        /// <value>
        /// <c>true</c> if allow external sharing otherwise, <c>false</c>.
        /// </value>
        public bool? AllowExternalSharing { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is external company sharing.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is external company sharing; otherwise, <c>false</c>.
        /// </value>
        public bool? IsExternalCompanySharing { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

    }
}