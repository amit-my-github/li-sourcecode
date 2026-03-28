namespace LI.BusinessLayer.Integrations.MicrosoftTeams
{
    /// <summary>
    /// Microsoft teams configuration class
    /// </summary>
    public class MicrosoftTeamsConfiguration
    {
        #region Properties

        /// <summary>
        /// Gets or sets the base URL.
        /// </summary>
        /// <value>
        /// The base URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string BaseUrl { get; set; }

        #endregion
    }
}
