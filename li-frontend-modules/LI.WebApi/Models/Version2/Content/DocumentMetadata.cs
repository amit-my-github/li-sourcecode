using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Content
{
    /// <summary>
    /// Document metadata class
    /// </summary>
    [DataContract(Namespace = ApiNamespace.ModelPrefix + "Version2/Content/DocumentMetadata")]
    public class DocumentMetadata
    {
        /// <summary>
        /// Unique identifier of document.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember(Order = 1)]
        public string Id { get; set; }

        /// <summary>
        /// Permalink url of document.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember(Order = 2, EmitDefaultValue = false)]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the primary title.
        /// </summary>
        /// <value>
        /// The primary title.
        /// </value>
        [DataMember(Order = 3)]
        public string PrimaryTitle { get; set; }

        /// <summary>
        /// Gets or sets the secondary title.
        /// </summary>
        /// <value>
        /// The secondary title.
        /// </value>
        [DataMember(Order = 4)]
        public string SecondaryTitle { get; set; }

        /// <summary>
        /// Title of document.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [DataMember(Order = 5)]
        public string TitleText { get; set; }

        /// <summary>
        /// Summary of document.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        [DataMember(Order = 6, EmitDefaultValue = false)]
        public string Summary { get; set; }

        /// <summary>
        /// Jurisdiction of document.
        /// </summary>
        /// <value>
        /// The jurisdiction.
        /// </value>
        [DataMember(Order = 7, EmitDefaultValue = false)]
        public string Jurisdiction { get; set; }

        /// <summary>
        /// Document type of document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        [DataMember(Order = 8, EmitDefaultValue = false)]
        public ICollection<string> DocumentTypes { get; set; }

        /// <summary>
        /// Law area of document.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "To exclude property from output, it should be null when no value.")]
        [DataMember(Order = 9, EmitDefaultValue = false)]
        public ICollection<string> LawArea { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        [DataMember(Order = 10, EmitDefaultValue = false)]
        public string Publisher { get; set; }

        /// <summary>
        /// Source of document.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "To exclude property from output, it should be null when no value.")]
        [DataMember(Order = 11, EmitDefaultValue = false)]
        public ICollection<string> Sources { get; set; }

        /// <summary>
        /// Issuing institution of document.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        [DataMember(Order = 12, EmitDefaultValue = false)]
        public string IssuingInstitution { get; set; }

        /// <summary>
        /// Publication number of document.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        [DataMember(Order = 13, EmitDefaultValue = false)]
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Issue number of document.
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        [DataMember(Order = 14, EmitDefaultValue = false)]
        public string IssueNumber { get; set; }

        /// <summary>
        /// Case number of document.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        [DataMember(Order = 15, EmitDefaultValue = false)]
        public string CaseNumber { get; set; }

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
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "To exclude property from output, it should be null when no value.")]
        [DataMember(Order = 19, EmitDefaultValue = false)]
        public ICollection<string> Authors { get; set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        [DataMember(Order = 20, EmitDefaultValue = false)]
        public string SourceType { get; set; }

        /// <summary>
        /// Case number of document.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        [DataMember(Order = 21, EmitDefaultValue = false)]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the search numbers.
        /// </summary>
        /// <value>
        /// The search numbers.
        /// </value>
        [DataMember(Order = 22, EmitDefaultValue = false)]
        public ICollection<string> SearchNumbers { get; set; }

        /// <summary>
        /// Gets or sets the date modification.
        /// </summary>
        /// <value>
        /// The date modification.
        /// </value>
        [DataMember(Order = 23, EmitDefaultValue = false)]
        public string DateModification { get; set; }
    }
}