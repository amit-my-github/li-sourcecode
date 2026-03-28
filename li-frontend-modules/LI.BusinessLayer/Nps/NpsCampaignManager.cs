using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Integrations.Jira;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Nps;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Nps
{
	/// <summary>
	/// Nps campaign manager class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="INpsCampaignManager" />
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	public class NpsCampaignManager : BusinessBase, INpsCampaignManager
	{
		#region Member Variables

		/// <summary>
		/// The jira manager
		/// </summary>
		private readonly IJiraManager _jiraManager;

		/// <summary>
		/// The mail manager
		/// </summary>
		private readonly IMailManager _mailManager;

		/// <summary>
		/// The NPS feedback campaign unit of work
		/// </summary>
		private readonly INpsFeedbackCampaignUnitOfWork _npsFeedbackCampaignUnitOfWork;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="NpsCampaignManager" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="jiraManager">The jira manager.</param>
		/// <param name="mailManager">The mail manager.</param>
		/// <param name="npsFeedbackCampaignUnitOfWork">The NPS feedback campaign unit of work.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
		public NpsCampaignManager(string subSiteCode, IJiraManager jiraManager, IMailManager mailManager, INpsFeedbackCampaignUnitOfWork npsFeedbackCampaignUnitOfWork)
		{
			_jiraManager = jiraManager;
			_mailManager = mailManager;
			_npsFeedbackCampaignUnitOfWork = npsFeedbackCampaignUnitOfWork;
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
			_mailManager.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_mailManager.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Delete the records from campaign date.
		/// </summary>
		/// <param name="campaignDate">The campaign date.</param>
		/// <param name="companyId">The company identifier.</param>
		public void DeleteFromCampaignDate(DateTime campaignDate, int? companyId)
		{
			_npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
			_npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.DeleteFromCampaignDate(campaignDate, companyId, FeedbackCampaignCode.NPS);
		}

		/// <summary>
		/// Adds the NPS campaign.
		/// </summary>
		/// <param name="npsCampaign">The NPS campaign.</param>
		public void AddNpsCampaign(CampaignData npsCampaign)
		{
			if (npsCampaign != null)
			{
				var npsCampaignDetail = Mapper.Map<CampaignData, NpsFeedbackCampaign>(npsCampaign);
				var npsFeedbackCampaignId = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.AddCampaign(npsCampaignDetail);
				if (npsFeedbackCampaignId > 0)
				{
					var npsFeedbackCampaignDriver = Mapper.Map<ICollection<NpsFeedbackCampaignDriverMetadata>, ICollection<NpsFeedbackCampaignDriver>>(npsCampaign.SurveyDrivers);
					foreach (var driver in npsFeedbackCampaignDriver)
					{
						driver.NpsFeedbackCampaignId = npsFeedbackCampaignId;
					}
					_npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignDriversRepository.AddFeedbackCampaignDrivers(npsFeedbackCampaignDriver);
				}
			}
		}

		/// <summary>
		/// Creates the jira issue.
		/// </summary>
		/// <param name="npsCampaignsData">The nps campaigns data.</param>
		public void CreateJiraIssue(ICollection<CampaignData> npsCampaignsData)
		{
			if (npsCampaignsData != null)
			{
				var jiraConfiguration = new JiraConfiguration
				{
					BaseUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JiraApiBaseUrl, SubSiteCode),
					UserName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JiraApiUserName, SubSiteCode),
					Password = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JiraApiPassword, SubSiteCode)
				};
				var description = new StringBuilder();
				const string customerSourceField = "customfield_14613";
				const string productCustomField = "customfield_15895";
				foreach (var campaignData in npsCampaignsData)
				{
					if (campaignData.UserId != null)
					{
						var userDetail = _npsFeedbackCampaignUnitOfWork.AppUserRepository.GetUserDataById(campaignData.UserId ?? 0);
						description.Clear();
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Date, UiCultureCode) + ": " + CultureHelper.GetShortDate(UiCultureCode, campaignData.AddedDate));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.NpsDashboardHeader, UiCultureCode) + ": " + campaignData.Score);
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Email, UiCultureCode) + ": " + (!string.IsNullOrWhiteSpace(campaignData.EmailAddress) ? campaignData.EmailAddress : "-"));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.TelephoneNumber, UiCultureCode) + ": " + (!string.IsNullOrWhiteSpace(campaignData.Telephone) ? campaignData.Telephone : "-"));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.UserName, UiCultureCode) + ": " + (!string.IsNullOrWhiteSpace(userDetail.FullName) ? userDetail.FullName : string.Empty));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Customer, UiCultureCode) + ": " + (!string.IsNullOrWhiteSpace(userDetail.CompanyName) ? userDetail.CompanyName : string.Empty));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.AccountManager, UiCultureCode) + ": " + (!string.IsNullOrWhiteSpace(userDetail.AccountManager) ? userDetail.AccountManager : "-"));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Comments, UiCultureCode) + ": " + (!string.IsNullOrWhiteSpace(campaignData.Comment) ? campaignData.Comment : "-"));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Url, UiCultureCode) + ": " + campaignData.Url);
						description.AppendLine();
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.NpsFeedbackSelectedDriversText, UiCultureCode) + ": " + (campaignData.SurveyDrivers.HasItem() ? "" : "-"));
						AddSelectedDrivers(campaignData, description);
						description.AppendLine();
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.NpsFeedbackContactRequestText, UiCultureCode) + ": " + (campaignData.AllowContactToUser ? TextResourceManager.GetResource(TextResourceKeys.Yes, UiCultureCode) : "-"));
						description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Remarks, UiCultureCode) + ": " + (!string.IsNullOrWhiteSpace(campaignData.Remarks) ? campaignData.Remarks : "-"));
						var jiraIssueDescription = new JiraIssue
						{
							Summary = string.Format(CultureInfo.InvariantCulture, "{0}: {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.NpsFeedbackText, UiCultureCode), CultureHelper.GetShortDate(UiCultureCode, campaignData.AddedDate), campaignData.Score),
							Description = description.ToString(),
							Project = new JiraProject
							{
								Key = "SCD"
							},
							IssueType = new JiraIssueType
							{
								Name = "Story"
							},
							Priority = new JiraPriority
							{
								Name = "Undefined"
							}
						};
						jiraIssueDescription.CustomFields.AddRange(
							new List<JiraCustomField>
							{
								new JiraCustomField
								{
									Name = productCustomField,
									Values = new List<JiraCustomFieldValue>
									{
										new JiraCustomFieldValue
										{
											Value = "LI"
										}
									}
								},
								new JiraCustomField
								{
									Name = customerSourceField,
									Value = new JiraCustomFieldValue
									{
										Value = "NPS"
									}
								}
							});
						_jiraManager.CreateIssue(jiraConfiguration, jiraIssueDescription);
						SendMail(jiraIssueDescription, userDetail);
					}
				}
			}
		}

		/// <summary>
		/// Sends the mail.
		/// </summary>
		/// <param name="jiraIssue">The jira issue.</param>
		/// <param name="userDetail">The user detail.</param>
		private void SendMail(JiraIssue jiraIssue, AppUserDTO userDetail)
		{
			if (!string.IsNullOrWhiteSpace(userDetail.Email))
			{
				var mailData = new MailData
				{
					FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
					IsHtmlBody = true,
					ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FeedbackEmailSendTo, SubSiteCode),
					FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
				};
				_mailManager.TemplateKey = Template.NpsFeedbackCampaign;
				var searchEncodedUrl = string.Format(CultureInfo.InvariantCulture, "text ~ '{0}' and text ~ '{1}'", jiraIssue.Summary, userDetail.FullName).ToUrlEncode();
				var templatePlaceholder = new Dictionary<string, string>
				{
					{Placeholder.SubjectText, jiraIssue.Summary},
					{Placeholder.Description, string.Concat("<br/>",jiraIssue.Description.Replace("\r\n","<br/><br/>"))},
					{Placeholder.JiraLink, string.Concat(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JiraSearchBaseUrl, SubSiteCode), searchEncodedUrl)}
				};
				_mailManager.TemplatePlaceholders = templatePlaceholder;
				_mailManager.SetTemplate();
				_mailManager.SendMail(mailData);
			}
		}

		/// <summary>
		/// Adds the selected drivers.
		/// </summary>
		/// <param name="campaignData">The campaign data.</param>
		/// <param name="driverData">The driver data.</param>
		private void AddSelectedDrivers(CampaignData campaignData, StringBuilder driverData)
		{
			if (campaignData.SurveyDrivers.HasItem())
			{
				var driverDetails = campaignData.SurveyDrivers;
				var feedbackDriverMetadata = new Dictionary<string, ICollection<NpsFeedbackCampaignDriverMetadata>>();
				if (string.Equals(campaignData.UsageType, NpsUsageType.First, StringComparison.OrdinalIgnoreCase))
				{
					SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Activation, string.Empty);
					SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Help, string.Empty);
					SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.ProductExperience, string.Empty);
				}
				else
				{
					var score = campaignData.Score;
					var driverRoot = score == 9 || score == 10 ? NpsFeedbackCampaignDriverPrefix.PromoterRoot + "_" : NpsFeedbackCampaignDriverPrefix.DetractorRoot + "_";
					SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.OverallExperience, driverRoot);
					SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Content, driverRoot);
					SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Product, driverRoot);
					SetDriverDetails(driverDetails, feedbackDriverMetadata, NpsFeedbackCampaignDriverPrefix.Support, driverRoot);

				}
				foreach (var driver in feedbackDriverMetadata)
				{
					AddDriverDetails(driverData, driver);
				}
			}
		}

		/// <summary>
		/// Sets the driver details.
		/// </summary>
		/// <param name="driverDetails">The driver details.</param>
		/// <param name="feedbackDriverMetadata">The feedback driver metadata.</param>
		/// <param name="code">The code.</param>
		/// <param name="driverRoot">The driver root.</param>
		private static void SetDriverDetails(ICollection<NpsFeedbackCampaignDriverMetadata> driverDetails, Dictionary<string, ICollection<NpsFeedbackCampaignDriverMetadata>> feedbackDriverMetadata, string code, string driverRoot)
		{
			if (driverDetails.Any(x => x.Code.Contains(code)))
			{
				var subOptionsCode = !string.IsNullOrWhiteSpace(driverRoot) ? driverRoot + code : code;
				var driverData = driverDetails.Where(x => x.Code.StartsWith(subOptionsCode + "_", StringComparison.OrdinalIgnoreCase)).Select(x => new NpsFeedbackCampaignDriverMetadata
				{
					Code = x.Code,
					Remarks = x.Remarks
				}).ToList();
				feedbackDriverMetadata.Add(code, driverData);
			}
		}

		/// <summary>
		/// Adds the driver details.
		/// </summary>
		/// <param name="driverData">The driver data.</param>
		/// <param name="driver">The driver.</param>
		private void AddDriverDetails(StringBuilder driverData, KeyValuePair<string, ICollection<NpsFeedbackCampaignDriverMetadata>> driver)
		{
			var description = new StringBuilder();
			var resourceKey = string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, driver.Key);
			var driverDisplayText = TextResourceManager.GetResource(resourceKey, UiCultureCode);
			if (driver.Value.HasItem())
			{
				foreach (var subOptions in driver.Value)
				{
					var subOptionKey = string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, subOptions.Code);
					var subOptionDisplayText = !string.IsNullOrWhiteSpace(subOptions.Remarks) ? string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", driverDisplayText, TextResourceManager.GetResource(subOptionKey, UiCultureCode), subOptions.Remarks) : string.Format(CultureInfo.InvariantCulture, "{0}.{1}", driverDisplayText, TextResourceManager.GetResource(subOptionKey, UiCultureCode));
					description.AppendLine(subOptionDisplayText);
				}
			}
			else
			{
				description.AppendLine(driverDisplayText);
			}
			driverData.Append(description);
		}

		#endregion
	}
}
