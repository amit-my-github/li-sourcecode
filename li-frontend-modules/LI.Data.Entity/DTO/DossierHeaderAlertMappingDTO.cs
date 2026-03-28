using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Dossier header alert mapping dto class
    /// </summary>
    /// <seealso cref="DossierHeaderAlertMapping" />
    [Serializable]
    public class DossierHeaderAlertMappingDTO : DossierHeaderAlertMapping
    {
        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the header document identifier.
        /// </summary>
        /// <value>
        /// The header document identifier.
        /// </value>
        public long? HeaderDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the last newsletter sent on.
        /// </summary>
        /// <value>
        /// The last newsletter sent on.
        /// </value>
        public DateTime? LastNewsletterSentOn { get; set; }

        /// <summary>
        /// Gets or sets the dossier alert map identifier.
        /// </summary>
        /// <value>
        /// The dossier alert map identifier.
        /// </value>
        public int DossierAlertMapId { get; set; }

        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        public string AlertName { get; set; }
    }
}
