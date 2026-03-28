namespace LI.Model.BusinessModel.AcademicBookshop.Navigation
{

    /// <summary>
    /// Academic Bookshop Item Class
    /// </summary>
    public class FilterItem
    {
        #region Properties

        /// <summary>
        /// Gets or sets the display text.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        public string DisplayText { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the type of the navigation.
        /// </summary>
        /// <value>
        /// The type of the navigation.
        /// </value>
        public string NavigationType { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public double SortingPriority { get; set; }

        #endregion

    }
}