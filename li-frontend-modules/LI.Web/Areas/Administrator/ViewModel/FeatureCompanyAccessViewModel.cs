using LI.Model.BusinessModel.Company;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Feature access setting view model class
    /// </summary>
    public class FeatureCompanyAccessViewModel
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
        public int FeatureId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The feature name.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the feature name.
        /// </summary>
        /// <value>
        /// The feature name.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminFeatureAccessFeatureText))]
        public string FeatureName { get; set; }

        #endregion
    }
}