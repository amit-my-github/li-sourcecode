using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add custom filter on homepage request class
    /// </summary>
    public class AddCustomFilterOnHomepageRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the custom filter identifier.
        /// </summary>
        /// <value>
        /// The custom filter identifier.
        /// </value>
        public ICollection<int> CustomFilterIds { get; set; }

        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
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
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

    }
}
