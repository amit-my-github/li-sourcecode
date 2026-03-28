using System.ComponentModel.DataAnnotations;
using LI.Web.Core.Resources;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Bookmark viewModel
    /// </summary>
    public class BookmarkViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.BookmarkName))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is add.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is add; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdd { get; set; }

        #endregion
    }
}