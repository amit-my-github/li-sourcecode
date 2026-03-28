namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Preview color selection view model class
    /// </summary>
    public class PreviewColorSelectionViewModel
    {
        /// <summary>
        /// Gets or sets the color of the primary.
        /// </summary>
        /// <value>
        /// The color of the primary.
        /// </value>
        public string PrimaryColor { get; set; }
        
        /// <summary>
        /// Gets or sets the color of the secondary.
        /// </summary>
        /// <value>
        /// The color of the secondary.
        /// </value>
        public string SecondaryColor { get; set; }
        
        /// <summary>
        /// Gets or sets the color of the secondary fore.
        /// </summary>
        /// <value>
        /// The color of the secondary fore.
        /// </value>
        public string SecondaryForeColor { get; set; }

        /// <summary>
        /// Gets or sets the sub site id.
        /// </summary>
        /// <value>
        /// The sub site id.
        /// </value>
        public int SubSiteId { get; set; }
    }
}