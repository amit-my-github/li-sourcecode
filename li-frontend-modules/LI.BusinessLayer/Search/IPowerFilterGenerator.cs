using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the power filter generator.
    /// </summary>
    public interface IPowerFilterGenerator : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the applied filters.
        /// </summary>
        /// <value>
        /// The applied filters.
        /// </value>
        ICollection<string> AppliedFilters { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>Returns power filters</returns>
        ICollection<Model.BusinessModel.Search.PowerFilter> Generate(SolrResult result);

        #endregion
    }
}
