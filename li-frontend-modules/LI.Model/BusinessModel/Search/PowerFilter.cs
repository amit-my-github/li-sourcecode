namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Power filter class
    /// </summary>
    public class PowerFilter
    {
        #region Properties

        /// <summary>
        /// Gets or sets the group text.
        /// </summary>
        /// <value>
        /// The group text.
        /// </value>
        public string GroupText { get; set; }

        /// <summary>
        /// Gets or sets the display text.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        public string DisplayText { get; set; }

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

        #endregion
    }
}
