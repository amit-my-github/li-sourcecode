using LI.Web.Core.General.WebEnums;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Front end action message view model class
    /// </summary>
    public class FrontEndActionMessageViewModel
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
        /// Gets or sets the messages.
        /// </summary>
        /// <value>
        /// The messages.
        /// </value>
        public ICollection<string> Messages { get; set; }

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