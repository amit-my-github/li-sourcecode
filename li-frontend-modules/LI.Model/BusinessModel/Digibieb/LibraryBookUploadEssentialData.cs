using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Library book upload essential data class
    /// </summary>
    public class LibraryBookUploadEssentialData
    {

        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookUploadEssentialData"/> class.
        /// </summary>
        public LibraryBookUploadEssentialData()
        {
            LawAreas = new List<string>();
            LibraryCollectionNames = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; }

        /// <summary>
        /// Gets the library collection names.
        /// </summary>
        /// <value>
        /// The library collection names.
        /// </value>
        public ICollection<string> LibraryCollectionNames { get; private set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        #endregion

    }
}
