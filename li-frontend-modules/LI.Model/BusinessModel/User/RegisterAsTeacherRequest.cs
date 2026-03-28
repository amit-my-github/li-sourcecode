using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Register as teacher request class
    /// </summary>
    public class RegisterAsTeacherRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterAsTeacherRequest"/> class.
        /// </summary>
        public RegisterAsTeacherRequest()
        {
            Fields = new List<string>();
            ProfessionalRoles = new List<string>();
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
        /// Gets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        public ICollection<string> Fields { get; private set; }

        /// <summary>
        /// Gets or sets the discipline identifier.
        /// </summary>
        /// <value>
        /// The discipline identifier.
        /// </value>
        public long? DisciplineId { get; set; }

        /// <summary>
        /// Gets the professional roles.
        /// </summary>
        /// <value>
        /// The professional roles.
        /// </value>
        public ICollection<string> ProfessionalRoles { get; private set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the phone no.
        /// </summary>
        /// <value>
        /// The phone no.
        /// </value>
        public string PhoneNo { get; set; }

        #endregion
    }
}
