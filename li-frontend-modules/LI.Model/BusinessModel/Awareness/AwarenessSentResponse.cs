using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness sent response class
    /// </summary>
    public class AwarenessSentResponse
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SentAlerts"/> class.
        /// </summary>
        public AwarenessSentResponse()
        {
            SentAlerts = new List<SentAlert>();
        }

        #endregion

        /// <summary>
        /// Gets or sets the sent alerts.
        /// </summary>
        /// <value>
        /// The sent alerts.
        /// </value>
        public ICollection<SentAlert> SentAlerts { get;  private  set; }

        /// <summary>
        /// Gets or sets the total awarness sent.
        /// </summary>
        /// <value>
        /// The total awareness sent.
        /// </value>
        public int TotalAwarenessSent { get; set; }
    }
}