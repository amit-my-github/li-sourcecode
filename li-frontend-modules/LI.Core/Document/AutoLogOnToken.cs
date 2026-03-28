using System;
using System.Runtime.Serialization;

namespace LI.Core.Document
{
    /// <summary>
    /// Auto Log On Class.
    /// </summary>
    public class AutoLogOnToken
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [DataMember(Name = "u")]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the expired on.
        /// </summary>
        /// <value>
        /// The expired on.
        /// </value>
        [DataMember(Name = "t")]
        public DateTime ExpiredOn { get; set; }
    }
}
