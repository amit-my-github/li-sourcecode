namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// CustomFilter user detail class
    /// </summary>
    public class CustomFilterUserDetail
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
        /// Gets or sets the added from.
        /// </summary>
        /// <value>
        /// The added from.
        /// </value>
        public string AddedFrom { get; set; }

        /// <summary>
        /// Gets or sets the access right.
        /// </summary>
        /// <value>
        /// The access right.
        /// </value>
        public string AccessRight { get; set; }

        #endregion
    }
}