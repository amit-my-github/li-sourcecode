namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company statistics data class.
    /// </summary>
    public class CompanyStatistic
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        /// <value>
        /// The identifier id.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the CompanyId.
        /// </summary>
        /// <value>
        /// The CompanyId.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the year.
        /// </summary>
        /// <value>
        /// The year.
        /// </value>
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the month.
        /// </summary>
        /// <value>
        /// The month.
        /// </value>
        public int Month { get; set; }

        /// <summary>
        /// Gets or sets the total paid users.
        /// </summary>
        /// <value>
        /// The total paid users.
        /// </value>
        public int TotalPaidUsers { get; set; }

        /// <summary>
        /// Gets or sets the total free users.
        /// </summary>
        /// <value>
        /// The total free users.
        /// </value>
        public int TotalFreeUsers { get; set; }

        /// <summary>
        /// Gets or sets the maximum users.
        /// </summary>
        /// <value>
        /// The maximum users.
        /// </value>
        public int MaximumUsers { get; set; }
    }
}