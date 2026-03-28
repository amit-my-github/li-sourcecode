using LI.Model.BusinessModel.Nps;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// Interface for the NPS dashboard provider.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsDashboardProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the general NPS statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the general NPS statistics response.
        /// </returns>
        GeneralStatisticsResponse GetGeneralStatistics(NpsDashboardRequest request);

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Company net promoter score response
        /// </returns>
        ICollection<CompanyNetPromoterScoreData> GetCompanyNetPromoterScore(NpsDashboardRequest request);

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Net promoter score chart data response.
        /// </returns>
        NetPromoterScoreChartResponse GetNetPromoterScoreChartData(NpsDashboardRequest request);

        /// <summary>
        /// Gets the user Nps campaigns.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of the user campaign response.
        /// </returns>
        UserCampaignResponse GetUserCampaigns(NpsDashboardRequest request);


        #endregion
    }
}
