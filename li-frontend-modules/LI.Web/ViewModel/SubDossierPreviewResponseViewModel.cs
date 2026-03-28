using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// View model for sub dossier preview response
    /// </summary>
    public class SubDossierPreviewResponseViewModel
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceOptionViewModel"/> class.
        /// </summary>
        public SubDossierPreviewResponseViewModel()
        {
            LinkedAlerts = new List<LinkedAlertViewModel>();
            AlertInfo = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the linked on date.
        /// </summary>
        /// <value>
        /// The linked on date.
        /// </value>
        public string LinkedOnDate { get; set; }

        /// <summary>
        /// Gets or sets the last newsletter sent on.
        /// </summary>
        /// <value>
        /// The last newsletter sent on.
        /// </value>
        public string LastNewsletterSentOn { get; set; }

        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        public string AlertName { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        public ICollection<string> AlertInfo { get; private set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier header identifier.
        /// </summary>
        /// <value>
        /// The dossier header identifier.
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
        /// Gets or sets the linked alerts.
        /// </summary>
        /// <value>
        /// The linked alerts.
        /// </value>
        public ICollection<LinkedAlertViewModel> LinkedAlerts { get; private set; }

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