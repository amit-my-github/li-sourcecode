using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Preview view model class
    /// </summary>
    public class PreviewViewModel
    {
        #region Construtor and Finalizer

        /// <summary>
        /// Initializes a new instance of the PreviewViewModel class.
        /// </summary>
        public PreviewViewModel()
        {
            Snippets = new List<string>();
            SpecialFeatureLinks = new List<SpecialFeatureLink>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the truncated summary.
        /// </summary>
        /// <value>
        /// The truncated summary.
        /// </value>
        public string TruncatedSummary { get; set; }

        /// <summary>
        /// Gets or sets the without fallback URL.
        /// </summary>
        /// <value>
        /// The without fallback URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string WithoutFallbackUrl { get; set; }

        /// <summary>
        /// Gets or sets the without highlighting URL.
        /// </summary>
        /// <value>
        /// The without highlighting URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string WithoutHighlightingUrl { get; set; }

        /// <summary>
        /// Gets or sets the permalink URL.
        /// </summary>
        /// <value>
        /// The permalink URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string PermalinkUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is law browser document.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is law browser document; otherwise, <c>false</c>.
        /// </value>
        public bool IsLawBrowserDocument { get; set; }

        /// <summary>
        /// Gets or sets the metadata.
        /// </summary>
        /// <value>
        /// The metadata.
        /// </value>
        public ICollection<PreviewMetadata> Metadata { get; set; }

        /// <summary>
        /// Gets or sets the related dossiers.
        /// </summary>
        /// <value>
        /// The related dossiers.
        /// </value>
        public ICollection<RelatedDossier> RelatedDossiers { get; set; }

        /// <summary>
        /// Gets or sets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        public ICollection<string> Tags { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? DossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is display more summary link.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is display more summary link; otherwise, <c>false</c>.
        /// </value>
        public bool IsDisplayMoreSummaryLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is display more dossier link.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is display more dossier link; otherwise, <c>false</c>.
        /// </value>
        public bool IsDisplayMoreDossierLink { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is fallback on.
        /// </summary>
        /// <value>
        /// true indicate fallback is on
        /// </value>
        public bool IsFallbackOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is book.
        /// </summary>
        /// <value>
        /// true indicate source type fall in book category
        /// </value>
        public bool IsBook { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the snippets.
        /// </summary>
        /// <value>
        /// The snippets.
        /// </value>
        public ICollection<string> Snippets { get; set; }

        /// <summary>
        /// Gets the special feature links.
        /// </summary>
        /// <value>
        /// The special feature links.
        /// </value>
        public ICollection<SpecialFeatureLink> SpecialFeatureLinks { get; }

        #endregion
    }
}