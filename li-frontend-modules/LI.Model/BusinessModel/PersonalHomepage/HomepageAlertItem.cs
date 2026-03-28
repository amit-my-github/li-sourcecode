using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage alert item class
    /// </summary>
    public class HomepageAlertItem
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageAlertItem"/> class.
        /// </summary>
        public HomepageAlertItem()
        {
            SearchInfo = new Dictionary<string, ICollection<string>>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the homepage awareness identifier.
        /// </summary>
        /// <value>
        /// The homepage awareness identifier.
        /// </value>
        public int HomepageAwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<string>> SearchInfo { get; private set; }

        /// <summary>
        /// Gets or sets the new result count.
        /// </summary>
        /// <value>
        /// The new result count.
        /// </value>
        public int NewResultCount { get; set; }

        /// <summary>
        /// Gets or sets the awareness documents.
        /// </summary>
        /// <value>
        /// The awareness documents.
        /// </value>
        public List<Search.Document> AwarenessDocuments { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the last view identifier.
        /// </summary>
        /// <value>
        /// The last view identifier.
        /// </value>
        public string LastViewId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [show tooltip].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show tooltip]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowTooltip { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send alert email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send alert email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pinned.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is pinned; otherwise, <c>false</c>.
        /// </value>
        public bool IsPinned { get; set; }

        /// <summary>
        /// Gets or sets the Modified date.
        /// </summary>
        /// <value>
        /// The Modified date.
        /// </value>
        public DateTime ModifiedDate { get; set; }

        #endregion
    }
}
