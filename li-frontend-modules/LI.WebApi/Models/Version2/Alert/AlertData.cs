using System.Collections.Generic;
using LI.WebApi.Core.Constants;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Alert
{
    /// <summary>
    /// Alert data
    /// </summary>
    [DataContract(Namespace = ApiNamespace.ModelPrefix + "Version2/Alert/Alert")]
    public class AlertData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AlertData"/> class.
        /// </summary>
        public AlertData()
        {
            Filters = new List<string>();
        }

        /// <summary>
        /// Alert identifier
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember(Order = 1)]
        public int Id { get; set; }

        /// <summary>
        /// Name of alert
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [DataMember(Order = 2)]
        public string Name { get; set; }

        /// <summary>
        /// Search type of alert
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        [DataMember(Order = 3)]
        public string SearchType { get; set; }

        /// <summary>
        /// Value indicating whether this alert is shared.
        /// </summary>
        /// <value>
        ///   <c>true</c> if shared; otherwise, <c>false</c>.
        /// </value>
        [DataMember(Order = 4)]
        public bool Shared { get; set; }

        /// <summary>
        /// Total number of email sent of alert.
        /// </summary>
        /// <value>
        /// The total email sent.
        /// </value>
        [DataMember(Order = 5)]
        public int TotalEmailSent { get; set; }

        /// <summary>
        /// Created date of alert in UTC date format
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        [DataMember(Order = 6)]
        public string DateCreated { get; set; }

        /// <summary>
        /// Search text of alert
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [DataMember(Order = 7)]
        public string SearchText { get; set; }

        /// <summary>
        /// Filters applied in alert
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        [DataMember(Order = 8)]
        public ICollection<string> Filters { get; set; }
    }
}