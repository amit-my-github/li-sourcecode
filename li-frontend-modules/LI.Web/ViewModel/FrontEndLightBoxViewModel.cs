namespace LI.Web.ViewModel
{
    /// <summary>
    /// Front end light box view model class
    /// </summary>
    public class FrontEndLightBoxViewModel
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the title text (Ensure to use less text due to support responsive).
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }
        
        /// <summary>
        /// Gets or sets the CSS class.
        /// </summary>
        /// <value>
        /// The CSS class.
        /// </value>
        public string CssClass { get; set; }

        /// <summary>
        /// Gets or sets the div identifier.
        /// </summary>
        /// <value>
        /// The div identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Div")]
        public string DivId { get; set; }
        
        #endregion
    }
}