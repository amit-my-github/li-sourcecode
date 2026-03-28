
namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Filter suggestion class
    /// </summary>
    public class FilterSuggestion
    {
        /// <summary>
        /// Gets or sets the search field.
        /// </summary>
        /// <value>
        /// The search field.
        /// </value>
        public string SearchField { get; set; }

        /// <summary>
        /// Gets or sets the search term.
        /// </summary>
        /// <value>
        /// The search term.
        /// </value>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public string Filter { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        /// <value>
        /// The group identifier.
        /// </value>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the index of the filter.
        /// </summary>
        /// <value>
        /// The index of the filter.
        /// </value>
        public int FilterIndex { get; set; }
    }
}
