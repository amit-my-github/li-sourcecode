using LI.Model.BusinessModel.General;
using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Move to alumni company request class
    /// </summary>
    public class MoveToAlumniCompanyRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveToAlumniCompanyRequest"/> class.
        /// </summary>
        public MoveToAlumniCompanyRequest()
        {
            FieldData = new List<MoveToAlumniCompanyFieldData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the when to move.
        /// </summary>
        /// <value>
        /// The when to move.
        /// </value>
        public string WhenToMove { get; set; }

        /// <summary>
        /// Gets or sets the scheduled on.
        /// </summary>
        /// <value>
        /// The scheduled on.
        /// </value>
        public DateTime? ScheduledOn { get; set; }

        /// <summary>
        /// Gets the field data.
        /// </summary>
        /// <value>
        /// The field data.
        /// </value>
        public ICollection<MoveToAlumniCompanyFieldData> FieldData { get; private set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        #endregion
    }
}
