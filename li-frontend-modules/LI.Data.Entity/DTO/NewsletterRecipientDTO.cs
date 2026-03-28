using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Newsletter recipient dto class
    /// </summary>
    /// <seealso cref="NewsletterRecipient" />
    [Serializable]
    public class NewsletterRecipientDTO : NewsletterRecipient
    {
        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the user status.
        /// </summary>
        /// <value>
        /// The user status.
        /// </value>
        public string UserStatus { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }
    }
}
