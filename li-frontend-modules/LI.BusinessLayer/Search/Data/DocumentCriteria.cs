namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Document criteria class
    /// </summary>
    public class DocumentCriteria
    {
        #region Properties

        /// <summary>
        /// Gets or sets the minimum sorting priority.
        /// </summary>
        /// <value>
        /// The minimum sorting priority.
        /// </value>
        public int? MinimumSortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the maximum sorting priority.
        /// </summary>
        /// <value>
        /// The maximum sorting priority.
        /// </value>
        public int? MaximumSortingPriority { get; set; }

        #endregion
    }
}