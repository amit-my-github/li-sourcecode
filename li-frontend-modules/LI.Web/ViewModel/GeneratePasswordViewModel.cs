namespace LI.Web.ViewModel
{
    /// <summary>
    /// Generate password view model class
    /// </summary>
    public class GeneratePasswordViewModel : BaseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is view generate password button.
        /// </summary>
        /// <value>
        /// True if this instance is view generate password button; otherwise, false.
        /// </value>
        public bool IsViewGeneratePasswordButton { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        #endregion
    }
}