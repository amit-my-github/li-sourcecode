using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Data.Entity;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Nps;
using System;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Nps campaign statistic manager class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsCampaignStatisticManager : BusinessBase, INpsCampaignStatisticManager
    {
        #region Member Variables

        /// <summary>
        /// The Nps campaign statistic repository
        /// </summary>
        private readonly INpsFeedbackCampaignStatisticRepository _npsCampaignStatisticRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsCampaignManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsCampaignStatisticRepository">The nps campaign statistic repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public NpsCampaignStatisticManager(string subSiteCode, INpsFeedbackCampaignStatisticRepository npsCampaignStatisticRepository)
        {
            _npsCampaignStatisticRepository = npsCampaignStatisticRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Delete the records from campaign date.
        /// </summary>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteFromCampaignDate(DateTime campaignDate, int? companyId)
        {
            _npsCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _npsCampaignStatisticRepository.DeleteFromCampaignDate(campaignDate, companyId, FeedbackCampaignCode.NPS);
        }


        /// <summary>
        /// Adds the NPS campaign statistic.
        /// </summary>
        /// <param name="campaignStatistic">The campaign statistic.</param>
        public void AddNpsCampaignStatistic(CompanyNetPromoterScoreData campaignStatistic)
        {
            if (campaignStatistic != null && campaignStatistic.Impressions > 0)
            {
                var npsCampaignStatistic = Mapper.Map<CompanyNetPromoterScoreData, NpsFeedbackCampaignStatistic>(campaignStatistic);
                _npsCampaignStatisticRepository.AddNpsCampaignStatistic(npsCampaignStatistic);
            }
        }

        #endregion
    }
}
