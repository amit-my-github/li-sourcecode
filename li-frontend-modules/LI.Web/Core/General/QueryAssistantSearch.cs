using System;
using System.Collections.Generic;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Query assistant search class
    /// </summary>
    [Serializable]
    public class QueryAssistantSearch
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryAssistantSearch"/> class.
        /// </summary>
        public QueryAssistantSearch()
        {
            LawAreas = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search description.
        /// </summary>
        /// <value>
        /// The search description.
        /// </value>
        public string SearchDescription { get; set; }

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public string Query { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        #endregion
    }
}