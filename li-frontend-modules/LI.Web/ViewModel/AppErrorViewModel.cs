using LI.Web.Core.General.WebEnums;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Application error view model class
    /// </summary>
    public class AppErrorViewModel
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
        /// Gets or sets a value indicating whether show home page link
        /// </summary>
        /// <value>
        ///  if true the messsage contain home page link .
        /// </value>
        public bool ShowHomepageLink { get; set; }

        /// <summary>
        /// Gets or sets the error identifier.
        /// </summary>
        /// <value>
        /// The error identifier.
        /// </value>
        public string ErrorId { get; set; }

        /// <summary>
        /// Gets or sets the browser information view model.
        /// </summary>
        /// <value>
        /// The browser information view model.
        /// </value>
        public BrowserInformationViewModel BrowserInformationViewModel { get; set; }

        /// <summary>
        /// Gets or sets the type of the error.
        /// </summary>
        /// <value>
        /// The type of the error.
        /// </value>
        public string ErrorType { get; set; }

        /// <summary>
        /// Gets or sets the error subtype.
        /// </summary>
        /// <value>
        /// The error subtype.
        /// </value>
        public string ErrorSubtype { get; set; }

        #endregion
    }
}