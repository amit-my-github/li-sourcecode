namespace LI.Web.ViewModel.PublicPage
{
    /// <summary>
    /// Group button view model class
    /// </summary>
    public class GroupButtonViewModel
    {
        /// <summary>
        /// Gets or sets the url.
        /// </summary>
        /// <value>
        /// The url.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string CallToActionUrl { get; set; }


        /// <summary>
        /// Gets or sets the button text.
        /// </summary>
        /// <value>
        /// The button text.
        /// </value>
        public string ButtonText { get; set; }
    }
}