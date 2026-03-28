using System.Collections.Generic;
using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Change alert owner request class
    /// </summary>
    public class ChangeAlertOwnerRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeAlertOwnerRequest"/> class.
        /// </summary>
        public ChangeAlertOwnerRequest()
        {
            AlertOwners = new List<AlertOwner>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert owners.
        /// </summary>
        /// <value>
        /// The alert owners.
        /// </value>
        public ICollection<AlertOwner> AlertOwners { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is request from admin.
        /// </summary>
        /// <value>
        ///   true, if this instance is request from admin; otherwise, false.
        /// </value>
        public bool IsRequestFromAdmin { get; set; }

        #endregion
    }
}