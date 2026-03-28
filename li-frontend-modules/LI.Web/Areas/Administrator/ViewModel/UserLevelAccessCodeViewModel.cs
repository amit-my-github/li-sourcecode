using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User level access code view model class
    /// </summary>
    public class UserLevelAccessCodeViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        public string PublicationTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is assign to company/user level or not.  
        /// </value>
        public bool HasAccess { get; set; }


        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<UserLevelSubSiteAccess> SubSites { get; set; }
    }
}