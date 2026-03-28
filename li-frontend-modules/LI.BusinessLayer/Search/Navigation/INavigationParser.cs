using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Interface for the navigation parser.
    /// </summary>
    public interface INavigationParser : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the group sorting priority.
        /// </summary>
        /// <value>
        /// The group sorting priority.
        /// </value>
        Dictionary<string, int> GroupSortingPriority { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns navigation parse result</returns>
        NavigationParseResult Parse(SolrResult result, int? userId);

        #endregion
    }
}
