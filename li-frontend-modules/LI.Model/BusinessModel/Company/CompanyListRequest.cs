namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company list request class
    /// </summary>
    public class CompanyListRequest
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the sort order.
        /// </summary>
        /// <value>
        /// The sort order.
        /// </value>
        public string SortOrder { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the type of the filter.
        /// </summary>
        /// <value>
        /// The type of the filter.
        /// </value>
        public string FilterType { get; set; }
        
    }
}