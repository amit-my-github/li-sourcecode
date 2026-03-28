using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Pilot user mailing response class
    /// </summary>
    [DataContract]
    public class PilotUserMailingResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [DataMember(Order = 1)]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the success count.
        /// </summary>
        /// <value>
        /// The success count.
        /// </value>
        [DataMember(Order = 2, Name = "MailSendSuccess")]
        public int SuccessCount { get; set; }

        /// <summary>
        /// Gets or sets the failure count.
        /// </summary>
        /// <value>
        /// The failure count.
        /// </value>
        [DataMember(Order = 3, Name = "MailSendFailure")]
        public int FailureCount { get; set; }

        #endregion
    }
}
