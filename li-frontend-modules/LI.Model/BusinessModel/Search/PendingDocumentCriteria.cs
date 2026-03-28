
namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Pending document criteria class
    /// </summary>
    public class PendingDocumentCriteria
    {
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
    }
}
