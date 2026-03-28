using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Source and catalog alert replay response class
    /// </summary>
    public class SourceAndCatalogAlertReplayResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAndCatalogAlertReplayResponse"/> class.
        /// </summary>
        public SourceAndCatalogAlertReplayResponse()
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

        /// <summary>
        /// Gets or sets the alert detail.
        /// </summary>
        /// <value>
        /// The alert detail.
        /// </value>
        public AlertDetail AlertDetail { get; set; }

        /// <summary>
        /// Gets or sets the validation message.
        /// </summary>
        /// <value>
        /// The validation message.
        /// </value>
        public string ValidationMessage { get; set; }

        #endregion
    }
}
