using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save compnay access right response class
    /// </summary>
    public class SaveCompanyAccessRightResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the deviation codes.
        /// </summary>
        /// <value>
        /// The deviation codes.
        /// </value>
        public ICollection<AccessCodeDeviation> DeviationCodes { get; set; }
    }
}