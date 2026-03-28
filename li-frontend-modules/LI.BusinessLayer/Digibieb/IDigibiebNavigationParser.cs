using System.Collections.Generic;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Digibieb Navigation Parser Interface
    /// </summary>
    public interface IDigibiebNavigationParser : IBusinessBase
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
        DigibiebNavigationResult Parse(SolrResult result);

        #endregion
    }
}
