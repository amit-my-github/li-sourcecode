using  System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save access code deviation request class
    /// </summary>
    public class SaveAccessCodeDeviationRequest
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<AccessCodeDeviation> AccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the company admin identifier.
        /// </summary>
        /// <value>
        /// The company admin identifier.
        /// </value>
        public int CompanyAdminId { get; set; }
    }
}