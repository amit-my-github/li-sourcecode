using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using LI.Web.Core.Annotations;
using MaximumLengthValue = LI.Core.Database.Tables.Alert;
namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Alert overview report view model class
    /// </summary>
    public class AlertOverviewReportViewModel
    {
        /// <summary>
        /// Gets or sets the companies data.
        /// </summary>
        /// <value>
        /// The companies data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CompanyData> CompaniesData { get; set; }

        /// <summary>
        /// Gets or sets the sort options.
        /// </summary>
        /// <value>
        /// The sort options.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public Dictionary<string, string> SortOptions { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the search options.
        /// </summary>
        /// <value>
        /// The search options.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public Dictionary<string, string> SearchOptions { get; set; }

        /// <summary>
        /// Gets or sets the search by.
        /// </summary>
        /// <value>
        /// The search by.
        /// </value>
        public string SearchBy { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [MaximumLength(MaximumLengthValue.Name)]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Indicates whether logged in user is LIAdmin.
        /// </summary>
        /// <value>
        /// The LIAdmin Indicator.
        /// </value>
        public bool IsLIAdmin { get; set; }

    }
}