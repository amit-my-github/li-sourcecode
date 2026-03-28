using LI.Web.ViewModel;

namespace LI.Web.Model
{
    /// <summary>
    /// Start sso request class
    /// </summary>
    public class StartSsoRequest
    {
        /// <summary>
        /// Gets or sets the partner identifier pid.
        /// </summary>
        /// <value>
        /// The partner identifier pid.
        /// </value>
        public string PartnerIdPid { get; set; }

        /// <summary>
        /// Gets or sets the type of the server detail.
        /// </summary>
        /// <value>
        /// The type of the server detail.
        /// </value>
        public string ServerDetailType { get; set; }

        /// <summary>
        /// Gets or sets the full sso URL.
        /// </summary>
        /// <value>
        /// The full sso URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string FullSsoUrl { get; set; }

        /// <summary>
        /// Gets or sets the home view.
        /// </summary>
        /// <value>
        /// The home view.
        /// </value>
        public HomeViewModel HomeView { get; set; }

    }
}