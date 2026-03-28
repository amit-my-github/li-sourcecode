namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Collection navigation filter detail.
    /// </summary>
    public class CollectionNavigationFilterDetail
    {
        #region Properties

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
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        public string Field { get; set; }

        #endregion
    }
}
