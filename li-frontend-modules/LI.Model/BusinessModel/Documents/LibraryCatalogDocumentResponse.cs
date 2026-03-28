using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Library document catalog response
    /// </summary>
    public class LibraryCatalogDocumentResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogDocumentResponse"/> class.
        /// </summary>
        public LibraryCatalogDocumentResponse()
        {
            LibraryCatalogInformation = new List<LibraryCatalogDocumentInformation>();
            Authors = new List<string>();
            Keywords = new List<string>();
            Urls = new List<LibraryCatalogUrlInformation>();
            LawAreas = new List<string>();
            Topics = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the library catalog.
        /// </summary>
        /// <value>
        /// The library catalog.
        /// </value>
        public LibraryCatalogDocument LibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets the library catalog information.
        /// </summary>
        /// <value>
        /// The library catalog information.
        /// </value>
        public ICollection<LibraryCatalogDocumentInformation> LibraryCatalogInformation { get; private set; }

        /// <summary>
        /// Gets or sets the author.
        /// </summary>
        /// <value>
        /// The author.
        /// </value>
        public ICollection<string> Authors { get; private set; }

        /// <summary>
        /// Gets or sets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        public ICollection<string> Keywords { get; private set; }

        /// <summary>
        /// Gets or sets the urls.
        /// </summary>
        /// <value>
        /// The urls.
        /// </value>
        public ICollection<LibraryCatalogUrlInformation> Urls { get; private set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        public ICollection<string> Topics { get; private set; }

        #endregion
    }
}