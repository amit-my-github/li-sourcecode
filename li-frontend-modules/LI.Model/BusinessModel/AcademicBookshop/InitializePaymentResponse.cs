namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Initialize payment response
    /// </summary>
    public class InitializePaymentResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the provider redirect URL.
        /// </summary>
        /// <value>
        /// The provider redirect URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ProviderRedirectUrl { get; set; }
        
        /// <summary>
        /// Gets or sets the bookshop order identifier.
        /// </summary>
        /// <value>
        /// The bookshop order identifier.
        /// </value>
        public long BookshopOrderId { get; set; }

        #endregion
    }
}
