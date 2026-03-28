using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Dossier alert mapping information response class
    /// </summary>
    public class DossierAlertMappingInformationResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierAlertMappingInformationResponse"/> class.
        /// </summary>
        public DossierAlertMappingInformationResponse()
        {
            Alerts = new Dictionary<int, string>();
            LinkedAlerts = new List<DossierLinkedAlert>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the Dossier.
        /// </summary>
        /// <value>
        /// The name of the Dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        public IDictionary<int, string> Alerts { get; private set; }

        /// <summary>
        /// Gets or sets the mapped by user.
        /// </summary>
        /// <value>
        /// The mapped by user.
        /// </value>
        public string MappedByUser { get; set; }

        /// <summary>
        /// Gets or sets the linked alerts.
        /// </summary>
        /// <value>
        /// The linked alerts.
        /// </value>
        public ICollection<DossierLinkedAlert> LinkedAlerts { get; private set; }

        #endregion
    }
}