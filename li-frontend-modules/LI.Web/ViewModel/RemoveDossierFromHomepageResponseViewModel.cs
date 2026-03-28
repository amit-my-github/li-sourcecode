namespace LI.Web.ViewModel
{
    /// <summary>
    /// Remove dossier from homepage response view model.
    /// </summary>
    public class RemoveDossierFromHomepageResponseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is success.
        /// </summary>
        /// <value>
        /// True, if successfully removed; otherwise, False.
        /// </value>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        #endregion
    }
}