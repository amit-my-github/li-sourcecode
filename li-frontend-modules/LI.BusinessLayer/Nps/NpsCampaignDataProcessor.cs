using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Nps;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Nps campaign data processor class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsCampaignDataProcessor : BusinessBase, INpsCampaignDataProcessor
    {
        #region Member variables

        /// <summary>
        /// The nps campaign manager
        /// </summary>
        private readonly INpsCampaignManager _npsCampaignManager;

        /// <summary>
        /// The nps campaign statistic manager
        /// </summary>
        private readonly INpsCampaignStatisticManager _npsCampaignStatisticManager;

        /// <summary>
        /// The feedback campaign provider
        /// </summary>
        private readonly IFeedbackCampaignProvider _feedbackCampaignProvider;

        /// <summary>
        /// The feature access provider
        /// </summary>
        private readonly IFeatureAccessProvider _featureAccessProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsCampaignDataProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsCampaignManager">The NPS campaign manager.</param>
        /// <param name="npsCampaignStatisticManager">The NPS campaign statistic manager.</param>
        /// <param name="feedbackCampaignProvider">The feedback campaign provider.</param>
        /// <param name="featureAccessProvider">The feature access provider.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public NpsCampaignDataProcessor(string subSiteCode, INpsCampaignManager npsCampaignManager, INpsCampaignStatisticManager npsCampaignStatisticManager, IFeedbackCampaignProvider feedbackCampaignProvider, IFeatureAccessProvider featureAccessProvider)
        {
            _npsCampaignManager = npsCampaignManager;
            _npsCampaignStatisticManager = npsCampaignStatisticManager;
            _feedbackCampaignProvider = feedbackCampaignProvider;
            _featureAccessProvider = featureAccessProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _npsCampaignManager.SubSiteCode = subSiteCode;
            _npsCampaignStatisticManager.SubSiteCode = subSiteCode;
            _feedbackCampaignProvider.SubSiteCode = subSiteCode;
            _featureAccessProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _npsCampaignManager.UiCultureCode = uiCultureCode;
            _npsCampaignStatisticManager.UiCultureCode = uiCultureCode;
            _feedbackCampaignProvider.UiCultureCode = uiCultureCode;
            _featureAccessProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the feedback campaign.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SaveFeedbackCampaign(NpsFeedbackRequest request)
        {
            if (request != null)
            {
                var feedbackCampaignId = _feedbackCampaignProvider.GetFeedbackIdByCode(request.FeedbackCampaignCode);
                _npsCampaignStatisticManager.AddNpsCampaignStatistic(GetCompanyNetPromoterScoreData(request, feedbackCampaignId));
                if (request.Score.HasValue && request.Score.Value >= 0)
                {
                    var npsCampaignData = new CampaignData
                    {
                        AddedDate = request.AddedDate,
                        Url = request.Url,
                        Language = request.Language,
                        Country = request.Country,
                        DateAdded = request.AddedDate,
                        AllowContactToUser = request.AllowContactToUser,
                        Comment = request.Comment,
                        ContactInfo = request.ContactInfo,
                        CompanyId = request.CompanyId,
                        UserId = request.UserId,
                        Score = request.Score,
                        TriggeredFrom = request.TriggeredFrom,
                        FeedbackCampaignId = feedbackCampaignId,
                        TrackingId = request.TrackingId,
                        UsageCriteriaTriggeredPoint = GetUsageCriteriaTriggeredPoint(request.UsageCriteriaTriggeredPoint, request.TriggeredFrom),
                        UsageType = request.UsageType,
                        Telephone = request.Telephone,
                        EmailAddress = request.EmailAddress,
                        Remarks = request.Remarks
                    };
                    npsCampaignData.SurveyDrivers.AddRange(request.SurveyDrivers);
                    npsCampaignData.SendFeedbackMail = _featureAccessProvider.IsEnable(request.UserId.Value, FeatureCode.SendNpsFeedbackMail) && !request.AllowContactToUser && request.Score < 9 && npsCampaignData.SurveyDrivers.HasItem() && string.Equals(request.FeedbackCampaignCode, FeedbackCampaignCode.NPS, StringComparison.OrdinalIgnoreCase);
                    _npsCampaignManager.AddNpsCampaign(npsCampaignData);
                    if (request.AllowContactToUser)
                    {
                        _npsCampaignManager.CreateJiraIssue(new List<CampaignData> { npsCampaignData });
                    }
                }
            }
        }

        /// <summary>
        /// Gets the usage criteria triggered point.
        /// </summary>
        /// <param name="usageCriteriaTriggeredPoint">The usage criteria triggered point.</param>
        /// <param name="triggeredFrom">The triggered from.</param>
        /// <returns>
        /// Returns the usage criteria triggered point.
        /// </returns>
        private static string GetUsageCriteriaTriggeredPoint(string usageCriteriaTriggeredPoint, string triggeredFrom)
        {
            if (string.Equals(triggeredFrom, NpsTriggerType.Search, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(usageCriteriaTriggeredPoint, UsageCriteriaTriggeredPoint.SearchWithoutFilter, StringComparison.OrdinalIgnoreCase))
                {
                    return UsageCriteriaTriggeredPoint.SearchWithoutFilter;
                }
                else if (string.Equals(usageCriteriaTriggeredPoint, UsageCriteriaTriggeredPoint.SearchWithFilter, StringComparison.OrdinalIgnoreCase))
                {
                    return UsageCriteriaTriggeredPoint.SearchWithFilter;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the company net promoter score data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="feedbackCampaignId">feedback campaign id</param>
        /// <returns>
        /// Returns Company net promoter score data
        /// </returns>
        private static CompanyNetPromoterScoreData GetCompanyNetPromoterScoreData(NpsFeedbackRequest request, long feedbackCampaignId)
        {
            var netPromoterScore = new CompanyNetPromoterScoreData
            {
                Impressions = 1,
                CompanyId = request.CompanyId,
                CampaignDate = request.AddedDate,
                DateAdded = request.AddedDate,
                FeedbackCampaignId = feedbackCampaignId,
                TriggeredFrom = request.TriggeredFrom,
                TrackingId = request.TrackingId
            };
            if (request.Score.HasValue)
            {
                netPromoterScore.Responses = 1;
                if (request.Score.Value <= 6)
                {
                    netPromoterScore.Detractors = 1;
                }
                else if (request.Score.Value >= 7 && request.Score.Value <= 8)
                {
                    netPromoterScore.Passives = 1;
                }
                else if (request.Score.Value >= 9 && request.Score.Value <= 10)
                {
                    netPromoterScore.Promoters = 1;
                }
                netPromoterScore.Score = (short)Math.Round(((double)netPromoterScore.Promoters * 100) - ((double)netPromoterScore.Detractors * 100));
            }
            return netPromoterScore;
        }

        #endregion
    }
}
