namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Customer segment class
    /// </summary>
    public class CustomerSegment
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the customer segment unit.
        /// </summary>
        /// <value>
        /// The name of the customer segment unit.
        /// </value>
        public string CustomerSegmentUnitName { get; set; }

    }
}
