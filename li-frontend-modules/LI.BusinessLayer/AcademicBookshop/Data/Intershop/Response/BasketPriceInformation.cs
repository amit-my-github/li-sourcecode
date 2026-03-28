namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Basket price information
    /// </summary>
    public class BasketPriceInformation
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the tax.
        /// </summary>
        /// <value>
        /// The tax.
        /// </value>
        public decimal? Tax { get; set; }

        /// <summary>
        /// Gets or sets the discount.
        /// </summary>
        /// <value>
        /// The discount.
        /// </value>
        public decimal? Discount { get; set; }

        /// <summary>
        /// Gets or sets the order total.
        /// </summary>
        /// <value>
        /// The order total.
        /// </value>
        public decimal? OrderTotal { get; set; }
        
        #endregion
    }
}
