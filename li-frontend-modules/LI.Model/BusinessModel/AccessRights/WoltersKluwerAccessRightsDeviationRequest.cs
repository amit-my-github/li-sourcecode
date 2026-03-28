namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save access code deviation request class
    /// </summary>
    public class WoltersKluwerAccessRightsDeviationRequest
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the requested by.
        /// </summary>
        /// <value>
        /// The requested by.
        /// </value>
        public int RequestedBy { get; set; }
    }
}