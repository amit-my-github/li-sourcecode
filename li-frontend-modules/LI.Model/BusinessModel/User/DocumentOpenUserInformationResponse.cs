using System;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Document open user information response class
    /// </summary>
    public class DocumentOpenUserInformationResponse
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime DateAdded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is use kluwer eip.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is use kluwer eip; otherwise, <c>false</c>.
        /// </value>
        public bool IsUseKluwerEip { get; set; }

    }
}