using LI.Model.BusinessModel.Performance;
using System.Collections.Generic;

namespace LI.PerformanceMetricDataCollector.Import.NewRelic
{
    /// <summary>
    /// New relic client interface
    /// </summary>
    public interface INewRelicClient
    {
        #region Methods

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns new relic transactions</returns>
        ICollection<PerformanceMetricDetailResponse> GetTransactions(PerformanceMetricDetailRequest request);

        #endregion
    }
}