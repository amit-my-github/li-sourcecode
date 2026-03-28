using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Navigation
{

    /// <summary>
    /// Academic Bookshop Navigation Parser Interface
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
        /// <returns>Returns digibieb navigation  result</returns>
        NavigationResult Parse(SolrResult result);

        #endregion
    }
}