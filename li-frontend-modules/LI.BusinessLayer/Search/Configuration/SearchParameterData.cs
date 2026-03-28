using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Search parameter data class
    /// </summary>
    public class SearchParameterData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchParameterData"/> class.
        /// </summary>
        public SearchParameterData()
        {
            Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            QueryParameters = new List<QueryParameterV2>();
            HighlightParameters = new List<QueryParameterV2>();
            SpellcheckParameters = new List<QueryParameterV2>();
            MoreLikeThisParameters = new List<QueryParameterV2>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the parameters.
        /// </summary>
        /// <value>
        /// The parameters.
        /// </value>
        public IDictionary<string, string> Parameters { get; private set; }

        /// <summary>
        /// Gets or sets the query parameters.
        /// </summary>
        /// <value>
        /// The query parameters.
        /// </value>
        public ICollection<QueryParameterV2> QueryParameters { get; private set; }

        /// <summary>
        /// Gets the highlight parameters.
        /// </summary>
        /// <value>
        /// The highlight parameters.
        /// </value>
        public ICollection<QueryParameterV2> HighlightParameters { get; private set; }

        /// <summary>
        /// Gets or sets the spell check parameters.
        /// </summary>
        /// <value>
        /// The spell check parameters.
        /// </value>
        public ICollection<QueryParameterV2> SpellcheckParameters { get; private set; }

        /// <summary>
        /// Gets the more like this parameters.
        /// </summary>
        /// <value>
        /// The more like this parameters.
        /// </value>
        public ICollection<QueryParameterV2> MoreLikeThisParameters { get; private set; }

        #endregion
    }
}
