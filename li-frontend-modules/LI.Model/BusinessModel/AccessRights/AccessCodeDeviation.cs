namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Access code deviation class
    /// </summary>
    public class AccessCodeDeviation
    {
        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        /// <value>
        /// The mode.
        /// </value>
        public string Mode { get; set; }

        /// <summary>
        /// Gets or sets the deviation code.
        /// </summary>
        /// <value>
        /// The deviation code.
        /// </value>
        public CompanyAccessCode DeviationCode { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }
    }
}