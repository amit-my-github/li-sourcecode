using System.Collections.Generic;

namespace LI.Model.BusinessModel.Logging
{
    /// <summary>
    /// Security log request class
    /// </summary>
    public class SecurityLogRequest
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityLogRequest"/> class.
        /// </summary>
        public SecurityLogRequest()
        {
            EmailAddresses = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int? EventId { get; set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>
        /// The remark.
        /// </value>
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets the email template.
        /// </summary>
        /// <value>
        /// The email template.
        /// </value>
        public string EmailTemplate { get; set; }

        /// <summary>
        /// Gets the email addresses.
        /// </summary>
        /// <value>
        /// The email addresses.
        /// </value>
        public ICollection<string> EmailAddresses { get; private set; }

        #endregion

    }
}