
namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Change password request class
    /// </summary>
    public class ChangePasswordRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }
        
        /// <summary>
        /// Gets or sets the new password.
        /// </summary>
        /// <value>
        /// The new password.
        /// </value>
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets the comp identifier.
        /// </summary>
        /// <value>
        /// The comp identifier.
        /// </value>
        public int CompId { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }
    }
}
