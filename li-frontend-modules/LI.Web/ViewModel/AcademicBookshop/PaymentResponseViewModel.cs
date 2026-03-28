namespace LI.Web.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Payment response view model class.
    /// </summary>
    public class PaymentResponseViewModel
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

        #endregion
    }
}
