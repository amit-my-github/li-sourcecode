using AutoMapper;
using LI.Model.BusinessModel.Nps;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Nps;
using LI.Web.ViewModel.Logging;
using StructureMap;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Nps feedback campaign manager class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackCampaignManager : INpsFeedbackCampaignManager
    {
        #region Member variables

        /// <summary>
        /// The nps service proxy
        /// </summary>
        private INpsFeedbackCampaignServiceProxy _npsServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the nps service.
        /// </summary>
        /// <value>
        /// The nps service.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public INpsFeedbackCampaignServiceProxy NpsService
        {
            get { return _npsServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<INpsFeedbackCampaignServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _npsServiceProxy = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified user is eligible for Nps feedback campaign (NPS).
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if the specified user is eligible for Nps feedback campaign (NPS); otherwise, false.
        /// </returns>
        public bool IsEligibleForNpsFeedbackCampaign(int userId)
        {
            return NpsService.IsEligibleForNpsFeedbackCampaign(userId);
        }

        /// <summary>
        /// Logs for NPS feedback campaign triggered.
        /// </summary>
        /// <param name="npsFeedbackLogViewModel">The NPS feedback log view model.</param>
        public void LogForNpsFeedbackCampaignTriggered(NpsFeedbackCampaignLogViewModel npsFeedbackLogViewModel)
        {
            var request = Mapper.Map<NpsFeedbackCampaignLogViewModel, NpsFeedbackCampaignLogRequest>(npsFeedbackLogViewModel);
            if (request != null)
            {
                request.UserId = SessionManager.UserId ?? 0;
                NpsService.LogForNpsFeedbackCampaignTriggered(request);
            }
        }

        /// <summary>
        /// Determines whether the user is eligible under usage criteria.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <param name="triggeredFrom">The triggered from.</param>
        /// <returns>
        /// True if the user is eligible under usage criteria; otherwise, false.
        /// </returns>
        public bool IsEligibleUnderUsageCriteria(int userId, string feedbackCampaignCode, string triggeredFrom)
        {
            return NpsService.IsEligibleUnderUsageCriteria(userId, feedbackCampaignCode, triggeredFrom);
        }

        /// <summary>
        /// Saves the feedback campaign.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SaveFeedbackCampaign(NpsFeedbackRequest request)
        {
            NpsService.SaveFeedbackCampaign(request);
        }

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns telephone number.
        /// </returns>
        public string GetTelephoneNumber(int userId)
        {
            return NpsService.GetTelephoneNumber(userId);
        }

        /// <summary>
        /// Gets the type of the usage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns usage type.
        /// </returns>
        public string GetUsageType(int userId)
        {
            return NpsService.GetUsageType(userId);
        }

        #endregion
    }
}