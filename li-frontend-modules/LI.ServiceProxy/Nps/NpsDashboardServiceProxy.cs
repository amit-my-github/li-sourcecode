using LI.Model.BusinessModel.Nps;
using System.Collections.Generic;

namespace LI.ServiceProxy.Nps
{
    /// <summary>
    /// NPS dashboard service proxy class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsDashboardServiceProxy : ServiceProxyBase, INpsDashboardServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsDashboardServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public NpsDashboardServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Nps/NpsDashboard/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the general statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns general statistics response.
        /// </returns>
        public GeneralStatisticsResponse GetGeneralStatistics(NpsDashboardRequest request)
        {
           return MakeRequest<GeneralStatisticsResponse, NpsDashboardRequest>("GetGeneralStatistics", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the user campaigns.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of the user campaign response.
        /// </returns>
        public UserCampaignResponse GetUserCampaigns(NpsDashboardRequest request)
        {
            return MakeRequest<UserCampaignResponse, NpsDashboardRequest>("GetUserCampaigns", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Net promoter score chart data response.
        /// </returns>
        public NetPromoterScoreChartResponse GetNetPromoterScoreChartData(NpsDashboardRequest request)
        {
            return MakeRequest<NetPromoterScoreChartResponse, NpsDashboardRequest>("GetNetPromoterScoreChartData", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns The company net promoter score response.
        /// </returns>
        public ICollection<CompanyNetPromoterScoreData> GetCompanyNetPromoterScore(NpsDashboardRequest request)
        {
            return MakeRequest<ICollection<CompanyNetPromoterScoreData>, NpsDashboardRequest>("GetCompanyNetPromoterScore", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
