namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Filter item class
    /// </summary>
    public class FilterItem
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int ParentSortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the parent value.
        /// </summary>
        /// <value>
        /// The parent value.
        /// </value>
        public string ParentValue { get; set; }

        /// <summary>
        /// Gets or sets the index.
        /// </summary>
        /// <value>
        /// The index.
        /// </value>
        public int Level { get; set; }

        #endregion
    }
}
