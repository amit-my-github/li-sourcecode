namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Remove custom filter from homepage request class.
    /// </summary>
    public class RemoveCustomFilterFromHomepageRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        #endregion
    }
}