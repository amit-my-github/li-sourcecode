using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Special feature search data class
    /// </summary>
    public class SpecialFeatureSearchData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureSearchData"/> class.
        /// </summary>
        public SpecialFeatureSearchData()
        {
            ParliamentDossierNumbers = new List<string>();
            SpecialFeatureLinks = new List<SpecialFeatureLink>();
            AlternativePublications = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the parliament dossier numbers.
        /// </summary>
        /// <value>
        /// The parliament dossier numbers.
        /// </value>
        public ICollection<string> ParliamentDossierNumbers { get; }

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
        /// Gets or sets a value indicating whether this instance is law.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is law; otherwise, <c>false</c>.
        /// </value>
        public bool IsLaw { get; set; }

        /// <summary>
        /// Gets or sets the current special feature link.
        /// </summary>
        /// <value>
        /// The current special feature link.
        /// </value>
        public SpecialFeatureLink CurrentSpecialFeatureLink { get; set; }

        /// <summary>
        /// Gets the special feature links.
        /// </summary>
        /// <value>
        /// The special feature links.
        /// </value>
        public ICollection<SpecialFeatureLink> SpecialFeatureLinks { get; }
        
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
        /// Gets or sets a value indicating whether show parliament dossier number navigation.
        /// </summary>
        /// <value>
        /// <c>true</c> if show parliament dossier number navigation; otherwise, <c>false</c>.
        /// </value>
        public bool ShowParliamentDossierNumberNavigation { get; set; }

        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <value>
        /// The alternative publications.
        /// </value>
        public ICollection<string> AlternativePublications { get; }

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; set; }

        #endregion
    }
}
