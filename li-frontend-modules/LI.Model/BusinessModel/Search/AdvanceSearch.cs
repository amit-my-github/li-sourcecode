using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Advance search class
    /// </summary>
    public class AdvanceSearch
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AdvanceSearch"/> class.
        /// </summary>
        public AdvanceSearch()
        {
            AdvanceFilters = new List<AdvanceFilter>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the title search text.
        /// </summary>
        /// <value>
        /// The title search text.
        /// </value>
        public string TitleSearchText { get; set; }

        /// <summary>
        /// Gets or sets the author search text.
        /// </summary>
        /// <value>
        /// The author search text.
        /// </value>
        public string AuthorSearchText { get; set; }

        /// <summary>
        /// Gets or sets the not search text.
        /// </summary>
        /// <value>
        /// The not search text.
        /// </value>
        public string NotSearchText { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the query operator.
        /// </summary>
        /// <value>
        /// The query operator.
        /// </value>
        public string QueryOperator { get; set; }

        /// <summary>
        /// Gets or sets the date filter field.
        /// </summary>
        /// <value>
        /// The date filter field.
        /// </value>
        public string DateFilterField { get; set; }

        /// <summary>
        /// Gets or sets the date filter start value.
        /// </summary>
        /// <value>
        /// The date filter start value.
        /// </value>
        public DateTime? DateFilterStartValue { get; set; }

        /// <summary>
        /// Gets or sets the date filter end value.
        /// </summary>
        /// <value>
        /// The date filter end value.
        /// </value>
        public DateTime? DateFilterEndValue { get; set; }

        /// <summary>
        /// Gets the advance filters.
        /// </summary>
        /// <value>
        /// The advance filters.
        /// </value>
        public ICollection<AdvanceFilter> AdvanceFilters { get; private set; }

        #endregion
    }
}
