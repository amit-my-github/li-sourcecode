using LI.Model.BusinessModel.Nps;
using System.Collections.Generic;

namespace LI.ServiceProxy.Nps
{
    /// <summary>
    /// Interface for the NPS dashboard service proxy.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsDashboardServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the general statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns general statistics response.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        GeneralStatisticsResponse GetGeneralStatistics(NpsDashboardRequest request);

        /// <summary>
        /// Gets the user campaigns.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of the user campaign response.
        /// </returns>
        UserCampaignResponse GetUserCampaigns(NpsDashboardRequest request);

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Net promoter score chart data response.
        /// </returns>
        NetPromoterScoreChartResponse GetNetPromoterScoreChartData(NpsDashboardRequest request);

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns The company net promoter score response.
        /// </returns>
        ICollection<CompanyNetPromoterScoreData> GetCompanyNetPromoterScore(NpsDashboardRequest request);

        #endregion
    }
}
