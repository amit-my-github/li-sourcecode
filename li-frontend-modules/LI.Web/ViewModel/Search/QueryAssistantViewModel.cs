using LI.Web.Core.General;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Query assistant view model class
    /// </summary>
    public class QueryAssistantViewModel : QueryAssistantSearch
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryAssistantViewModel"/> class.
        /// </summary>
        public QueryAssistantViewModel()
        {
            QueryTerms = new List<string>();
            DeletedQueryTerms = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the query terms.
        /// </summary>
        /// <value>
        /// The query terms.
        /// </value>
        public ICollection<string> QueryTerms { get; private set; }

        /// <summary>
        /// Gets the deleted query terms.
        /// </summary>
        /// <value>
        /// The deleted query terms.
        /// </value>
        public ICollection<string> DeletedQueryTerms { get; private set; }

        #endregion
    }
}