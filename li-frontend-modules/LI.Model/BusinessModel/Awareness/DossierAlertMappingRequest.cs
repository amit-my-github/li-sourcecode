using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Dossier alert mapping request class
    /// </summary>
    public class DossierAlertMappingRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierAlertMappingRequest"/> class.
        /// </summary>
        public DossierAlertMappingRequest()
        {
            LinkedAlerts = new List<DossierLinkedAlert>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the mapped by.
        /// </summary>
        /// <value>
        /// The mapped by.
        /// </value>
        public int MappedBy { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long DossierDocumentId { get; set; }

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