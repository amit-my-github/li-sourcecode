using System.Collections.Generic;
using LI.Web.ViewModel;

namespace LI.Web.Model
{
    /// <summary>
    /// Share search result request class.
    /// </summary>
    public class ShareSearchResultRequest
    {

        /// <summary>
        /// Gets or sets the share social media view model.
        /// </summary>
        /// <value>
        /// The share social media view model.
        /// </value>
        public ICollection<ShareSocialMediaViewModel> ShareSocialMediaViewModel { get; set; }

        /// <summary>
        /// Gets or sets the selected document identifier.
        /// </summary>
        /// <value>
        /// The selected document identifier.
        /// </value>
        public string SelectedDocId { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the type of the share or export.
        /// </summary>
        /// <value>
        /// The type of the share or export.
        /// </value>
        public string ShareOrExportType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export sub dossier call.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is export sub dossier call; otherwise, <c>false</c>.
        /// </value>
        public bool IsExportSubDossierCall { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }
    }
}