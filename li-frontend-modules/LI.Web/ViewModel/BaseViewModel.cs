namespace LI.Web.ViewModel
{
    /// <summary>
    /// Base View Model.
    /// </summary>
    public abstract class BaseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the action message.
        /// </summary>
        /// <value>
        /// The action message.
        /// </value>
        public PublicActionMessageViewModel PublicActionMessage { get; set; }

        #endregion
    }
}