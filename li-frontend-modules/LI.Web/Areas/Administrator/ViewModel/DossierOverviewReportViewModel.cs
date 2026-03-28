using LI.Model.BusinessModel.Company;
using LI.Web.Core.Annotations;
using System.Collections.Generic;
using MaximumLengthValue = LI.Core.Database.Tables.Dossier;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Dossier overview report view model class
    /// </summary>
    public class DossierOverviewReportViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOverviewReportViewModel"/> class.
        /// </summary>
        public DossierOverviewReportViewModel()
        {
            CompaniesData = new List<CompanyData>();
            SortOptions = new Dictionary<string, string>();
            SearchOptions = new Dictionary<string, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the companies data.
        /// </summary>
        /// <value>
        /// The companies data.
        /// </value>
        public ICollection<CompanyData> CompaniesData { get; private set; }

        /// <summary>
        /// Gets or sets the sort options.
        /// </summary>
        /// <value>
        /// The sort options.
        /// </value>
        public IDictionary<string, string> SortOptions { get; private set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [MaximumLength(MaximumLengthValue.Name)]
        public string SearchText { get; set; }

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
        public IDictionary<string, string> SearchOptions { get; private set; }

        /// <summary>
        /// Gets or sets the search by.
        /// </summary>
        /// <value>
        /// The search by.
        /// </value>
        public string SearchBy { get; set; }

        /// <summary>
        /// Gets or sets the dossier search text.
        /// </summary>
        /// <value>
        /// The dossier search text.
        /// </value>
        public DossierOverviewReportRequestViewModel DossierSearchText { get; set; }

        #endregion
    }
}