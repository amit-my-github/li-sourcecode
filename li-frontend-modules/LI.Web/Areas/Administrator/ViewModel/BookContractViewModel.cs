namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Book contract view model class
    /// </summary>
    public class BookContractViewModel
    {
        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        public int License { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is apply.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is apply; otherwise, <c>false</c>.
        /// </value>
        public bool IsApply { get; set; }
    }
}