using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Alert
{
    /// <summary>
    /// Alert metadata
    /// </summary>
    public class AlertMetadata
    {
        /// <summary>
        /// Name of alert.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [DataMember(Order = 1)]
        public string Name { get; set; }

        /// <summary>
        /// Search type of alert
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        [DataMember(Order = 2)]
        public string SearchType { get; set; }

        /// <summary>
        /// Date of sent email in UTC date format
        /// </summary>
        /// <value>
        /// The email sent on.
        /// </value>
        [DataMember(Order = 3)]
        public string EmailSentOn { get; set; }
    }
}