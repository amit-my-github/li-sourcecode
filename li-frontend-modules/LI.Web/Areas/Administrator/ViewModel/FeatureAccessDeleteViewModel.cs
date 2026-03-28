namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Feature access delete view model class
    /// </summary>
    public class FeatureAccessDeleteViewModel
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
        /// Gets or sets the type of the delete.
        /// </summary>
        /// <value>
        /// The type of the delete.
        /// </value>
        public string DeleteType { get; set; }

        #endregion
    }
}