using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Alert
{
    /// <summary>
    /// Alert view data
    /// </summary>
    public class AlertViewData
    {
        /// <summary>
        /// Identifier of view.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember(Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// Date of sent email in UTC date format.
        /// </summary>
        /// <value>
        /// The email sent on.
        /// </value>
        [DataMember(Order = 2)]
        public string EmailSentOn { get; set; }

        /// <summary>
        /// Number of documents sent in mail.
        /// </summary>
        /// <value>
        /// The document count.
        /// </value>
        [DataMember(Order = 3)]
        public int DocumentCount { get; set; }
    }
}