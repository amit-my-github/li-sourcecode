using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SpecialFeature
{
    /// <summary>
    /// Special feature meta data class
    /// </summary>
    public class SpecialFeatureMetadata
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureMetadata"/> class.
        /// </summary>
        public SpecialFeatureMetadata()
        {
            AlternativePublications = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the document title.
        /// </summary>
        /// <value>
        /// The document title.
        /// </value>
        public string DocumentTitle { get; set; }
        
        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        public string SpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets the special feature label.
        /// </summary>
        /// <value>
        /// The special feature label.
        /// </value>
        public string SpecialFeatureLabel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show law link.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show law link; otherwise, <c>false</c>.
        /// </value>
        public bool ShowLawLink { get; set; }

        /// <summary>
        /// Gets or sets the document identifier of law.
        /// </summary>
        /// <value>
        /// The document identifier of law.
        /// </value>
        public string DocumentIdOfLaw { get; set; }

        /// <summary>
        /// Gets or sets the special feature name of law.
        /// </summary>
        /// <value>
        /// The special feature name of law.
        /// </value>
        public string SpecialFeatureNameOfLaw { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show parliament summary link.
        /// </summary>
        /// <value>
        /// <c>true</c> if show parliament summary link; otherwise, <c>false</c>.
        /// </value>
        public bool ShowParliamentSummaryLink { get; set; }

        /// <summary>
        /// Gets or sets the parliament summary link label.
        /// </summary>
        /// <value>
        /// The parliament summary link label.
        /// </value>
        public string ParliamentSummaryLinkLabel { get; set; }

        /// <summary>
        /// Gets or sets the name of the parliament summary special feature.
        /// </summary>
        /// <value>
        /// The name of the parliament summary special feature.
        /// </value>
        public string ParliamentSummarySpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show special feature in breadcrumb.
        /// </summary>
        /// <value>
        /// <c>true</c> if show special feature in breadcrumb; otherwise, <c>false</c>.
        /// </value>
        public bool ShowSpecialFeatureInBreadcrumb { get; set; }

        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <value>
        /// The alternative publications.
        /// </value>
        public ICollection<string> AlternativePublications { get; }

        /// <summary>
        /// Gets or sets a value indicating whether to show reference message.
        /// </summary>
        /// <value>
        /// <c>true</c> if show reference message; otherwise, <c>false</c>.
        /// </value>
        public bool ShowReferenceMessage { get; set; }

        #endregion
    }
}
