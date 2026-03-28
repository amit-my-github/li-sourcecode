using LI.WebApi.Core.Constants;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Digibieb
{
    /// <summary>
    /// Library Source
    /// </summary>
    [DataContract(Name = "Source", Namespace = ApiNamespace.ModelPrefix + "Version2/Library")]
    public class LibrarySource
    {
        /// <summary>
        /// Date added of source.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        [DataMember(Order = 1)]
        public int? DateAdded { get; set; }

        /// <summary>
        /// Name of publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        [DataMember(Order = 2)]
        public string Publisher { get; set; }

        /// <summary>
        /// Source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        [DataMember(Order = 3)]
        public int? SourceId { get; set; }

        /// <summary>
        /// Name of source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [DataMember(Order = 4)]
        public string Source { get; set; }

        /// <summary>
        /// The ISBN/ISSN number of the source.
        /// </summary>
        /// <value>
        /// The isbnissn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [DataMember(Order = 5)]
        public string IsbnIssn { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        [DataMember(Order = 6)]
        public string IssueYear { get; set; }

    }
}