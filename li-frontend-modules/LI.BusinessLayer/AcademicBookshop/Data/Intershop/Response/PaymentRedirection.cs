namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Payment redirection class
    /// </summary>
    public class PaymentRedirection
    {
        #region Properties

        /// <summary>
        /// Gets or sets the provider redirect URL.
        /// </summary>
        /// <value>
        /// The provider redirect URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ProviderRedirectUrl { get; set; } 
        
        #endregion
    }
}
