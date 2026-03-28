using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Save homepage template response class
    /// </summary>
    public class SaveHomepageTemplateResponse
    {
        /// <summary>
        /// Gets or sets the homepage template identifier.
        /// </summary>
        /// <value>
        /// The homepage template identifier.
        /// </value>
        public int? HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the already added user and department list.
        /// </summary>
        /// <value>
        /// The already added user and department list.
        /// </value>
        public List<string> AlreadyAddedUserAndDepartmentList { get; set; }
    }
}
