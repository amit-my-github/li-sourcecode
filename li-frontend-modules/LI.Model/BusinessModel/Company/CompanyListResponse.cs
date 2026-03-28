using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company list response class
    /// </summary>
    public class CompanyListResponse
    {
        /// <summary>
        /// Gets or sets the company list.
        /// </summary>
        /// <value>
        /// The company list.
        /// </value>
        public ICollection<CompanyData> CompanyList { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

    }
}