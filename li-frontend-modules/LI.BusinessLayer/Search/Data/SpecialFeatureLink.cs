using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Special feature link class
    /// </summary>
    public class SpecialFeatureLink
    {
        #region Constructor and Finalizer
        
        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureLink"/> class.
        /// </summary>
        public SpecialFeatureLink()
        {
            KeyParameterValues = new List<string>();
        } 

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        
        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the lable on search result page.
        /// </summary>
        /// <value>
        /// The lable on search result page.
        /// </value>
        public string LabelOnSearchResultPage { get; set; }

        /// <summary>
        /// Gets or sets the label on reference filter.
        /// </summary>
        /// <value>
        /// The label on reference filter.
        /// </value>
        public string LabelOnFilterPanel { get; set; }

        /// <summary>
        /// Gets or sets the tooltip.
        /// </summary>
        /// <value>
        /// The tooltip.
        /// </value>
        public string Tooltip { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display in search result.
        /// </summary>
        /// <value>
        /// <c>true</c> if it is display in search result; otherwise, <c>false</c>.
        /// </value>
        public bool DisplayInSearchResult { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether to display in filter panel.
        /// </summary>
        /// <value>
        /// <c>true</c> if it is display in filter panel; otherwise, <c>false</c>.
        /// </value>
        public bool DisplayInFilterPanel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display in preview.
        /// </summary>
        /// <value>
        ///   <c>true</c> if it is display in preview; otherwise, <c>false</c>.
        /// </value>
        public bool DisplayInPreview { get; set; }

        /// <summary>
        /// Gets or sets the key parameter.
        /// </summary>
        /// <value>
        /// The key parameter.
        /// </value>
        public string KeyParameter { get; set; }
        
        /// <summary>
        /// Gets or sets the key parameter values.
        /// </summary>
        /// <value>
        /// The key parameter values.
        /// </value>
        public ICollection<string> KeyParameterValues { get; private set; }

        /// <summary>
        /// Gets or sets the filter query.
        /// </summary>
        /// <value>
        /// The filter query.
        /// </value>
        public string FilterQuery { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        #endregion
    }
}
