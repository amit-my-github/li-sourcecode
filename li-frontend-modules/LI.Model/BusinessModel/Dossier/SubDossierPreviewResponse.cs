using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Sub dossier preview response class
    /// </summary>
    public class SubDossierPreviewResponse
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierPreviewResponse"/> class.
        /// </summary>
        public SubDossierPreviewResponse()
        {
            AlertInfo = new Dictionary<string, ICollection<string>>();
            LinkedAlerts = new List<DossierLinkedAlert>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the linked on date.
        /// </summary>
        /// <value>
        /// The linked on date.
        /// </value>
        public DateTime? LinkedOnDate { get; set; }

        /// <summary>
        /// Gets or sets the last newsletter sent on.
        /// </summary>
        /// <value>
        /// The last newsletter sent on.
        /// </value>
        public DateTime? LastNewsletterSentOn { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<string>> AlertInfo { get; private set; }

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
        public long SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the permalink URL.
        /// </summary>
        /// <value>
        /// The permalink URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string PermalinkUrl { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the linked alerts.
        /// </summary>
        /// <value>
        /// The linked alerts.
        /// </value>
        public ICollection<DossierLinkedAlert> LinkedAlerts { get; private set; }

        /// <summary>
        /// Gets or sets the sub dossier count.
        /// </summary>
        /// <value>
        /// The sub dossier count.
        /// </value>
        public int SubDossierCount { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier document count.
        /// </summary>
        /// <value>
        /// The sub dossier document count.
        /// </value>
        public int SubDossierDocumentCount { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier source count.
        /// </summary>
        /// <value>
        /// The sub dossier source count.
        /// </value>
        public int SubDossierSourceCount { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier note count.
        /// </summary>
        /// <value>
        /// The sub dossier note count.
        /// </value>
        public int SubDossierNoteCount { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier catalog count.
        /// </summary>
        /// <value>
        /// The sub dossier catalog count.
        /// </value>
        public int SubDossierCatalogCount { get; set; }

        #endregion
    }
}
