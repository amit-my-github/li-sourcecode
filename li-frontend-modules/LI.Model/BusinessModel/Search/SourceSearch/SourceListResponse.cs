using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source list response class
    /// </summary>
    public class SourceListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceListResponse"/> class.
        /// </summary>
        public SourceListResponse()
        {
            Breadcrumb = new List<SourceBreadcrumb>();
            Navigation = new List<Navigation.NavigationGroup>();
            Sources = new List<SourceItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public ICollection<SourceBreadcrumb> Breadcrumb { get; private set; }

        /// <summary>
        /// Gets or sets the navigation.
        /// </summary>
        /// <value>
        /// The navigation.
        /// </value>
        public ICollection<Navigation.NavigationGroup> Navigation { get; private set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<SourceItem> Sources { get; private set; }

        #endregion
    }
}
