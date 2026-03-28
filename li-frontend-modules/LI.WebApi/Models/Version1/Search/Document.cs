using LI.WebApi.Core.Constants;
using LI.WebApi.Models.Version1.Search.SpecialFeature;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version1.Search
{
    /// <summary>
    /// Document
    /// </summary>
    [DataContract(Namespace = ApiNamespace.ModelPrefix + "Version1/Search/Document")]
    public class Document
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Document"/> class.
        /// </summary>
        public Document()
        {
            SearchNumbers = new List<string>();
            Topics = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Unique identifier of document.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember(Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// Title of document.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [DataMember(Order = 2)]
        public string Title { get; set; }

        /// <summary>
        /// Subtitle of document.
        /// </summary>
        /// <value>
        /// The subtitle.
        /// </value>
        [DataMember(Order = 3)]
        public string Subtitle { get; set; }

        /// <summary>
        /// Title for display.
        /// </summary>
        /// <value>
        /// The display title.
        /// </value>
        [DataMember(Order = 4)]
        public string DisplayTitle { get; set; }

        /// <summary>
        /// Subtitle for display.
        /// </summary>
        /// <value>
        /// The display subtitle.
        /// </value>
        [DataMember(Order = 5)]
        public string DisplaySubtitle { get; set; }

        /// <summary>
        /// Summary of document.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        [DataMember(Order = 6, EmitDefaultValue = false)]
        public string Summary { get; set; }

        /// <summary>
        /// Permalink url of document.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember(Order = 7, EmitDefaultValue = false)]
        public string Url { get; set; }

        /// <summary>
        /// Original Url of document.
        /// </summary>
        /// <value>
        /// The original URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember(Order = 8, EmitDefaultValue = false)]
        public string OriginalUrl { get; set; }

        /// <summary>
        /// Jurisdiction of document.
        /// </summary>
        /// <value>
        /// The jurisdiction.
        /// </value>
        [DataMember(Order = 9, EmitDefaultValue = false)]
        public string Jurisdiction { get; set; }

        /// <summary>
        /// Document type of document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        [DataMember(Order = 10, EmitDefaultValue = false)]
        public string DocumentType { get; set; }

        /// <summary>
        /// Law area of document.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        [DataMember(Order = 11, EmitDefaultValue = false)]
        public ICollection<string> LawArea { get; set; }

        /// <summary>
        /// Issuing institution of document.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        [DataMember(Order = 12, EmitDefaultValue = false)]
        public string IssuingInstitution { get; set; }

        /// <summary>
        /// Case number of document.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        [DataMember(Order = 13, EmitDefaultValue = false)]
        public string CaseNumber { get; set; }

        /// <summary>
        /// Publication number of document.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        [DataMember(Order = 14, EmitDefaultValue = false)]
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Issue number of document.
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        [DataMember(Order = 15, EmitDefaultValue = false)]
        public string IssueNumber { get; set; }

        /// <summary>
        /// Publication date of document. Format: yyyyMMdd.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        [DataMember(Order = 16, EmitDefaultValue = false)]
        public int? PublicationDate { get; set; }

        /// <summary>
        /// Enactment date of document. Format: yyyyMMdd.
        /// </summary>
        /// <value>
        /// The enactment date.
        /// </value>
        [DataMember(Order = 17, EmitDefaultValue = false)]
        public int? EnactmentDate { get; set; }

        /// <summary>
        /// Date when document added in LI. Format: yyyyMMdd.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        [DataMember(Order = 18, EmitDefaultValue = false)]
        public int? DateAdded { get; set; }

        /// <summary>
        /// Source of document.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [DataMember(Order = 19, EmitDefaultValue = false)]
        public ICollection<string> Sources { get; set; }

        /// <summary>
        /// Auto logon document open url, this URL is valid for 5 minutes.
        /// </summary>
        /// <value>
        /// The URL with automatic logon token.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember(Order = 20, EmitDefaultValue = false)]
        public string UrlWithAutoLogOnToken { get; set; }

        /// <summary>
        /// Gets or sets the search numbers.
        /// </summary>
        /// <value>
        /// The search numbers.
        /// </value>
        [DataMember(Order = 21, EmitDefaultValue = false)]
        public ICollection<string> SearchNumbers { get; }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <value>
        /// The special features.
        /// </value>
        [DataMember(Order = 22, EmitDefaultValue = false)]
        public ICollection<SpecialFeatureLink> SpecialFeatures { get; set; }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        [DataMember(Order = 23, EmitDefaultValue = false)]
        public ICollection<string> Topics { get; private set; }

        #endregion

    }
}