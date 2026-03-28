namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User detail 
    /// </summary>
    public class UserDetail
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
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is valid user.
        /// </summary>
        /// <value>
        ///   true, if this instance is valid user; otherwise, false.
        /// </value>
        public bool IsValidUser { get; set; }

        #endregion
    }
}