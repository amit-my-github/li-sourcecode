using LI.Model.BusinessModel.Nps;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for the nps campaign statistic provider.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsCampaignStatisticProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the general statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetGeneralStatistics(NpsDashboardRequest request);

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetCompanyNetPromoterScore(NpsDashboardRequest request);

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetNetPromoterScoreChartData(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod);

        #endregion
    }
}
