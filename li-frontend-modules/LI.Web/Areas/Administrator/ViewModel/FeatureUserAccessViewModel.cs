using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Feature access setting view model class
    /// </summary>
    public class FeatureUserAccessViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the companies data.
        /// </summary>
        /// <value>
        /// The companies data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CompanyData> CompaniesData { get; set; }

        /// <summary>
        /// Gets or sets the users data.
        /// </summary>
        /// <value>
        /// The users data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<AppUser> UsersData { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the feature identifier.
        /// </summary>
        /// <value>
        /// The feature identifier.
        /// </value>
        public long FeatureId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The feature name.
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
        /// Gets or sets the feature name.
        /// </summary>
        /// <value>
        /// The feature name.
        /// </value>
        public string FeatureName { get; set; }

        #endregion
    }
}