using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Alert
{
    /// <summary>
    /// Alert views response
    /// </summary>
    public class AlertViewsResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AlertViewsResponse"/> class.
        /// </summary>
        public AlertViewsResponse()
        {
            Views = new List<AlertViewData>();
        }

        /// <summary>
        /// Count of views.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 1)]
        public int Count { get; set; }

        /// <summary>
        /// List of views 
        /// </summary>
        /// <value>
        /// The views.
        /// </value>
        [DataMember(Order = 2)]
        public ICollection<AlertViewData> Views { get; set; }

    }
}