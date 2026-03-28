using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Pdf request class
    /// </summary>
    [DataContract]
    public class PdfRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfRequest"/> class.
        /// </summary>
        public PdfRequest()
        {
            Documents = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [DataMember]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        [DataMember]
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        [DataMember]
        public string SiteCode { get; set; }

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        [DataMember]
        public ICollection<string> Documents { get; private set; }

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
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        [DataMember]
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [DataMember]
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is requested from tree.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is requested from tree; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsRequestedFromTree { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is anonymous user.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is anonymous user; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsAnonymousUser { get; set; }

        /// <summary>
        /// Gets or sets the document header.
        /// </summary>
        /// <value>
        /// The document header.
        /// </value>
        [DataMember]
        public string DocumentHeader { get; set; }

        /// <summary>
        /// Gets or sets the law date.
        /// </summary>
        /// <value>
        /// The law date.
        /// </value>
        [DataMember]
        public string LawDate { get; set; }

        /// <summary>
        /// Gets or sets the UI culture code.
        /// </summary>
        /// <value>
        /// The UI culture code.
        /// </value>
        [DataMember]
        public string UiCultureCode { get; set; }

        #endregion
    }
}
