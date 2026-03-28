using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Remove company request class.
    /// </summary>
    public class RemoveCompanyRequest
    {
        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int? LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get; set; }

    }
}
