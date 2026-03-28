using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add selected dossiers on homepage view model class
    /// </summary>
    public class AddSelectedDossiersOnHomepageViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddSelectedDossiersOnHomepageViewModel"/> class.
        /// </summary>
        public AddSelectedDossiersOnHomepageViewModel()
        {
            Status = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets all ready added dossier items.
        /// </summary>
        /// <value>
        /// All ready added dossier items.
        /// </value>
        public Dictionary<long, string> AllReadyAddedDossierItems { get; set; }

        /// <summary>
        /// Gets or sets the new dossier items.
        /// </summary>
        /// <value>
        /// The new dossier items.
        /// </value>
        public Dictionary<long, string> NewDossierItems { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public ICollection<string> Status { get; private set; }

        #endregion
    }
}