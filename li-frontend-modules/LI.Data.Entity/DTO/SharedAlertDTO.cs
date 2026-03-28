using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Shared alert dto class
    /// </summary>
    /// <seealso cref="SharedAlert" />
    [Serializable]
    public class SharedAlertDTO : SharedAlert
    {
        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }
    }
}