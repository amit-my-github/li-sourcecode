using AutoMapper;
using LI.BusinessLayer.Company;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Nps;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Nps
{
	/// <summary>
	/// Nps campaign provider class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	public class NpsCampaignProvider : BusinessBase, INpsCampaignProvider
	{
		#region Member Variables

		/// <summary>
		/// The Nps campaign repository
		/// </summary>
		private readonly INpsFeedbackCampaignRepository _npsCampaignRepository;

		/// <summary>
		/// The company list provider
		/// </summary>
		private readonly ICompanyListProvider _companyListProvider;

		/// <summary>
		/// The feedback campaign provider
		/// </summary>
		private readonly IFeedbackCampaignProvider _feedbackCampaignProvider;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="NpsCampaignProvider"/> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="npsCampaignRepository">The NPS campaign repository.</param>
		/// <param name="companyListProvider">The company list provider.</param>
		/// <param name="feedbackCampaignProvider">The feedback campaign provider.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
		public NpsCampaignProvider(string subSiteCode, INpsFeedbackCampaignRepository npsCampaignRepository, ICompanyListProvider companyListProvider, IFeedbackCampaignProvider feedbackCampaignProvider)
		{
			_npsCampaignRepository = npsCampaignRepository;
			_companyListProvider = companyListProvider;
			_feedbackCampaignProvider = feedbackCampaignProvider;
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
			_companyListProvider.SubSiteCode = subSiteCode;
			_feedbackCampaignProvider.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_companyListProvider.UiCultureCode = uiCultureCode;
			_feedbackCampaignProvider.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Gets the user campaigns.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns list of campaigns data.
		/// </returns>
		public ICollection<CampaignData> GetUserNpsCampaigns(NpsDashboardRequest request)
		{
			var campaignData = new List<CampaignData>();
			if (request != null)
			{
				var companyIds = GetCompanyIds(request);
				var hasCompany = companyIds.Count == 0 && ((request.CompanyId.HasValue && request.CompanyId.Value > 0) || (request.CustomerSegmentId.HasValue && request.CustomerSegmentId.Value > 0));
				if (hasCompany)
				{
					return campaignData;
				}
				var limit = Math.Min(request.Limit, 150);
				var feedbackCampaignId = _feedbackCampaignProvider.GetFeedbackIdByCode(FeedbackCampaignCode.NPS);
				var npsFeedbackCampaigns = _npsCampaignRepository.GetUserNpsFeedbackCampaigns(StartOfDay(request.StartDate), EndOfDay(request.EndDate), companyIds, limit, feedbackCampaignId);
				foreach (var feedbackCampaign in npsFeedbackCampaigns)
				{
					var campaign = Mapper.Map<NpsFeedbackCampaignDTO, CampaignData>(feedbackCampaign);
					campaign.Contact = feedbackCampaign.AllowContactToUser ? TextResourceManager.GetResource(TextResourceKeys.Yes, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.No, UiCultureCode);
					campaignData.Add(campaign);
				}
			}
			return campaignData;
		}

		/// <summary>
		/// Starts the of day.
		/// </summary>
		/// <param name="theDate">The date.</param>
		/// <returns>
		/// Returns Date time
		/// </returns>
		public static DateTime StartOfDay(DateTime theDate)
		{
			return theDate.Date;
		}

		/// <summary>
		/// Ends the of day.
		/// </summary>
		/// <param name="theDate">The date.</param>
		/// <returns>
		/// Returns Date time
		/// </returns>
		public static DateTime EndOfDay(DateTime theDate)
		{
			return theDate.Date.AddDays(1).AddTicks(-1);
		}

		/// <summary>
		/// Gets the company ids.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns the company ids.
		/// </returns>
		private ICollection<int> GetCompanyIds(NpsDashboardRequest request)
		{
			var companyIds = new List<int>();
			if (request.CompanyId.HasValue && request.CompanyId.Value > 0)
			{
				companyIds.Add(request.CompanyId.Value);
			}
			else if (request.CustomerSegmentId.HasValue && request.CustomerSegmentId.Value > 0)
			{
				var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentId(request.CustomerSegmentId.Value);
				if (companiesUniqueIds.HasItem())
				{
					companyIds.AddRange(companiesUniqueIds);
				}
			}
			return companyIds;
		}

		#endregion
	}
}
