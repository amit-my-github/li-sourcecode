using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Document bookmarks view model class
    /// </summary>
    public class DocumentBookmarksViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentBookmarksViewModel"/> class.
        /// </summary>
        public DocumentBookmarksViewModel()
        {
            Bookmarks = new List<DocumentBookmarkViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets the bookmarks.
        /// </summary>
        /// <value>
        /// The bookmarks.
        /// </value>
        public ICollection<DocumentBookmarkViewModel> Bookmarks { get; private set; }

        #endregion
    }
}