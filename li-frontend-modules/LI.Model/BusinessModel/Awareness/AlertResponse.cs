using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert response class
    /// </summary>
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
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the total alert count.
        /// </summary>
        /// <value>
        /// The total alert count.
        /// </value>
        public int TotalAlertCount { get; set; }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        public ICollection<AlertData> Alerts { get; private set; }

        #endregion
    }
}
