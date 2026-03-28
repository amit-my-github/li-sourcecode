using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    ///  Share preSelection profile
    /// </summary>
    /// <seealso cref="SharePreSelectionProfile" />
    [Serializable]
    public class SharePreSelectionProfileDTO : SharePreSelectionProfile
    {
        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserFullName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }
    }
}