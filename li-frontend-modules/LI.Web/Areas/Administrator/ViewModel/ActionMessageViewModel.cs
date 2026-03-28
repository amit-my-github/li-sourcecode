using LI.Web.Core.General.WebEnums;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Front end action message view model class
    /// </summary>
    public class ActionMessageViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the type of the message.
        /// </summary>
        /// <value>
        /// The type of the message.
        /// </value>
        public MessageType MessageType { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the error identifier.
        /// </summary>
        /// <value>
        /// The error identifier.
        /// </value>
        public string ErrorId { get; set; }

        #endregion
    }
}