namespace LI.Web.ViewModel
{
    /// <summary>
    /// Maximum limit reach on personal homepage view model class
    /// </summary>
    public class MaxLimitReachOnPersonalHomepageViewModel
    {
        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the type of the widget.
        /// </summary>
        /// <value>
        /// The type of the widget.
        /// </value>
        public string WidgetType { get; set; }

        /// <summary>
        /// Gets or sets the sub message.
        /// </summary>
        /// <value>
        /// The sub message.
        /// </value>
        public string SubMessage { get; set; }
    }
}