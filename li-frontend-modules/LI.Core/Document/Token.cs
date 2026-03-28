using System;
using System.Runtime.Serialization;

namespace LI.Core.Document
{
    /// <summary>
    /// Token class
    /// </summary>
    [DataContract]
    public class Token
    {
        /// <summary>
        /// Gets or sets the universally unique identifier.
        /// </summary>
        /// <value>
        /// The universally unique identifier.
        /// </value>
        [DataMember(Name = "ui")]
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        [DataMember(Name = "d")]
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [DataMember(Name = "u")]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the time stamp.
        /// </summary>
        /// <value>
        /// The time stamp.
        /// </value>
        [DataMember(Name = "t")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the shared user email address.
        /// </summary>
        /// <value>
        /// The shared user email address.
        /// </value>
        [DataMember(Name = "s")]
        public string SharedUserEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the channel.
        /// </summary>
        /// <value>
        /// The channel.
        /// </value>
        [DataMember(Name = "c")]
        public string Channel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document matched.
        /// </summary>
        /// <value>
        /// Returns true if this instance is document matched otherwise false.
        /// </value>
        [DataMember(Name = "dm")]
        public bool? IsDocumentMatched { get; set; }

        /// <summary>
        /// Gets or sets the identity.
        /// </summary>
        /// <value>
        /// The identity.
        /// </value>
        [DataMember(Name = "i")]
        public string Identity { get; set; }
    }
}