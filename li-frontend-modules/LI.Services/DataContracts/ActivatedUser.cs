using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Activate user class
    /// </summary>
    [DataContract]
    public class ActivatedUser
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        [DataMember(Order = 1)]
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [DataMember(Order = 2)]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the email status.
        /// </summary>
        /// <value>
        /// The email status.
        /// </value>
        [DataMember(Order = 3)]
        public string EmailStatus { get; set; }
        
        #endregion

    }
}
