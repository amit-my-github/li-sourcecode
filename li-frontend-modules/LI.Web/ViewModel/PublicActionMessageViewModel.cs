using LI.Web.Core.General.WebEnums;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Public action message view model 
    /// </summary>
    public class PublicActionMessageViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the message main.
        /// </summary>
        /// <value>
        /// The message main.
        /// </value>
        public string MessageMain { get; set; }

        /// <summary>
        /// Gets or sets the message sub.
        /// </summary>
        /// <value>
        /// The message sub.
        /// </value>
        public string MessageSub { get; set; }

        /// <summary>
        /// Gets or sets the type of the message.
        /// </summary>
        /// <value>
        /// The type of the message.
        /// </value>
        public MessageType MessageType { get; set; }

        /// <summary>
        /// Gets or sets the error identifier.
        /// </summary>
        /// <value>
        /// The error identifier.
        /// </value>
        public string ErrorId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show message with background.
        /// </summary>
        /// <value>
        /// True if the message is show with background; otherwise, false.
        /// </value>
        public bool ShowMessageWithBackground { get; set; }

        #endregion
    }
}
