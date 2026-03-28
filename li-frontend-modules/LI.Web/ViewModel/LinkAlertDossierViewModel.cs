using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Link Alert Dossier View Model
    /// </summary>
    public class LinkAlertDossierViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LinkAlertDossierViewModel"/> class.
        /// </summary>
        public LinkAlertDossierViewModel()
        {
            AlertList = new Dictionary<int, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or Sets the selected Alert identifier.
        /// </summary>
        /// <value>
        /// Selected alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or Sets the dossier identifier.
        /// </summary>
        /// <value>
        /// Dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or Sets the SubDossier identifier.
        /// </summary>
        /// <value>
        /// Subdossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or Sets the dictionary of alert identifiers and names.
        /// </summary>
        /// <value>
        /// Dictionary of alert identifiers and names.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Alert))]
        public IDictionary<int, string> AlertList { get; private set; }

        /// <summary>
        /// Gets or Sets the Dossier Name
        /// </summary>
        /// <value>
        /// Dossier Name
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or Sets front end action message view model
        /// </summary>
        /// <value>
        /// Front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the header text.
        /// </summary>
        /// <value>
        /// The header text.
        /// </value>
        public string HeaderText { get; set; }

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
        public ICollection<LinkedAlertViewModel> LinkedAlerts { get; set; }

        #endregion
    }
}