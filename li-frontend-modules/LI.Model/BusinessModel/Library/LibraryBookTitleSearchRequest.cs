using System.Collections.Generic;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library Book Title Search Request
    /// </summary>
    public class LibraryBookTitleSearchRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookTitleSearchRequest"/> class.
        /// </summary>
        public LibraryBookTitleSearchRequest()
        {
            Titles = new List<string>();
            SourceIds = new List<int?>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the titles.
        /// </summary>
        /// <value>
        /// The titles.
        /// </value>
        public ICollection<string> Titles { get; private set; }

        /// <summary>
        /// Gets the source ids.
        /// </summary>
        /// <value>
        /// The source ids.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<int?> SourceIds { get; private set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        #endregion
    }
}
