
using System.Collections.Generic;
using System.Runtime.Serialization;
using LI.WebApi.Core.Constants;

namespace LI.WebApi.Models.Version2.Alert
{
    /// <summary>
    /// Alert response
    /// </summary>
    [DataContract(Namespace = ApiNamespace.ModelPrefix + "Version2/Alert")]
    public class AlertResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertResponse"/> class.
        /// </summary>
        public AlertResponse()
        {
            Alerts = new List<AlertData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Total count of alert.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 1)]
        public int Count { get; set; }

        /// <summary>
        /// List of Alerts
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        [DataMember(Order = 2)]
        public ICollection<AlertData> Alerts { get; private set; }

        #endregion
    }
}