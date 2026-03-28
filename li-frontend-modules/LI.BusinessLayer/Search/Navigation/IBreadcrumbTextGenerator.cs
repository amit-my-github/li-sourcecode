using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Interface for the breadcrumb text generator.
    /// </summary>
    public interface IBreadcrumbTextGenerator : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        ICollection<string> Filters { get; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int? UserId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the breadcrumb text.
        /// </summary>
        /// <returns>
        /// Returns breadcrumb text
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetBreadcrumbText();

        #endregion
    }
}
