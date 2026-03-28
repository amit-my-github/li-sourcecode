namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Document open preference request class
    /// </summary>
    public class DocumentOpenPreferenceRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the preference.
        /// </summary>
        /// <value>
        /// The preference.
        /// </value>
        public string Preference { get; set; }

        #endregion
    }
}
