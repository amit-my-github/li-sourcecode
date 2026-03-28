using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Interface for the search parameter configuration reader.
    /// </summary>
    public interface ISearchParameterConfigReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Reads this instance.
        /// </summary>
        /// <returns>Returns list of config data</returns>
        IDictionary<string, SearchParameterData> Read();

        #endregion
    }
}
