namespace LI.Model.BusinessModel.AcademicBookshop
{

    /// <summary>
    /// Order Request Class
    /// </summary>
    public class OrderRequest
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
        /// Gets or sets the order identifier.
        /// </summary>
        /// <value>
        /// The order identifier.
        /// </value>
        public long OrderId { get; set; }

        #endregion
    }
}