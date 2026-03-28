namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User create/edit response class.
    /// </summary>
    public class UserEditResponse
    {
        /// <summary>
        /// Gets or sets the response status.
        /// </summary>
        /// <value>
        /// The response status.
        /// </value>
        public string ResponseStatus { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }
    }
}
