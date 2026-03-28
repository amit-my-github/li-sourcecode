namespace LI.Model.BusinessModel.AcademicBookshop
{

    /// <summary>
    /// Product Request Class
    /// </summary>
    public class ProductRequest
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
        /// Gets or sets the product identifier.
        /// </summary>
        /// <value>
        /// The product identifier.
        /// </value>
        public string ProductId { get; set; }

        #endregion
    }
}