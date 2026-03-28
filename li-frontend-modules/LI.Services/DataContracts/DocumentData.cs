using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Document data class
    /// </summary>
    [DataContract]
    public class DocumentData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentData"/> class.
        /// </summary>
        public DocumentData()
        {
            Sources = new List<string>();
            AccessCodes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember]
        public string Url { get; set; }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        [DataMember]
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        [DataMember]
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the law identifier.
        /// </summary>
        /// <value>
        /// The law identifier.
        /// </value>
        [DataMember]
        public string LawId { get; set; }

        /// <summary>
        /// Gets or sets the type of the law document.
        /// </summary>
        /// <value>
        /// The type of the law document.
        /// </value>
        [DataMember]
        public string LawDocumentType { get; set; }

        /// <summary>
        /// Gets or sets the publication number.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        [DataMember]
        public string PublicationNumber { get; set; }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        [DataMember]
        public ICollection<string> AccessCodes { get; private set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        [DataMember]
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        [DataMember]
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the document visibility.
        /// </summary>
        /// <value>
        /// The document visibility.
        /// </value>
        [DataMember]
        public string DocumentVisibility { get; set; }

        /// <summary>
        /// Gets or sets the isbn issn.
        /// </summary>
        /// <value>
        /// The isbn issn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [DataMember]
        public string IsbnIssn { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        [DataMember]
        public DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the primary title.
        /// </summary>
        /// <value>
        /// The primary title.
        /// </value>
        [DataMember]
        public string PrimaryTitle { get; set; }

        #endregion
    }
}
