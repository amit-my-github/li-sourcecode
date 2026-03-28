using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Integrations.Jira;
using LI.BusinessLayer.Integrations.MicrosoftTeams;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.HelpCenter;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.HelpCenter;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Feedback management class
    /// </summary>
    public class FeedbackManagement : BusinessBase, IFeedbackManagement
    {
        #region Member variables

        /// <summary>
        /// The help center topic repository
        /// </summary>
        private readonly IHelpCenterFeedbackRepository _helpCenterFeedbackRepository;

        /// <summary>
        /// The jira manager
        /// </summary>
        private readonly IJiraManager _jiraManager;

        /// <summary>
        /// The help center subtopic repository
        /// </summary>
        private readonly IHelpCenterSubtopicRepository _helpCenterSubtopicRepository;
        
        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The microsoft teams client
        /// </summary>
        private readonly IMicrosoftTeamsClient _microsoftTeamsClient;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TopicManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterFeedbackRepository">The help center topic repository.</param>
        /// <param name="jiraManager">The jira manager.</param>
        /// <param name="helpCenterSubtopicRepository">The help center subtopic repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="microsoftTeamsClient">The microsoft teams client.</param>
        public FeedbackManagement(string subSiteCode, IHelpCenterFeedbackRepository helpCenterFeedbackRepository, IJiraManager jiraManager, IHelpCenterSubtopicRepository helpCenterSubtopicRepository, IAppUserRepository appUserRepository, IMicrosoftTeamsClient microsoftTeamsClient)
        {
            _helpCenterFeedbackRepository = helpCenterFeedbackRepository;
            _jiraManager = jiraManager;
            _helpCenterSubtopicRepository = helpCenterSubtopicRepository;
            _appUserRepository = appUserRepository;
            _microsoftTeamsClient = microsoftTeamsClient;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _jiraManager.SubSiteCode = subSiteCode;
            _microsoftTeamsClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _jiraManager.UiCultureCode = uiCultureCode;
            _microsoftTeamsClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the feedback identifier
        /// </returns>
        public long Save(HelpCenterFeedback request)
        {
            if (request == null)
            {
                return 0;
            }
            var content = Mapper.Map<HelpCenterFeedback, Data.Entity.HelpCenterFeedback>(request);
            var feedbackId = _helpCenterFeedbackRepository.Save(content);
            PostFeedbackInJira(request, feedbackId);
            PostFeedbackInMicrosoftTeams(feedbackId);
            return feedbackId;
        }

        /// <summary>
        /// Posts the feedback in jira.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="feedbackId">The feedback identifier.</param>
        private void PostFeedbackInJira(HelpCenterFeedback request, long feedbackId)
        {
            if (!request.IsHappy)
            {
                var jiraConfiguration = new JiraConfiguration
                {
                    BaseUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JiraApiBaseUrl, SubSiteCode),
                    UserName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JiraApiUserName, SubSiteCode),
                    Password = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.JiraApiPassword, SubSiteCode)
                };
                var jiraIssue = GetJiraIssue(request, feedbackId);
                _jiraManager.CreateIssue(jiraConfiguration, jiraIssue);
            }
        }

        /// <summary>
        /// Gets the jira issue.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="feedbackId">The feedback identifier.</param>
        /// <returns>
        /// Returns Jira issue
        /// </returns>
        private JiraIssue GetJiraIssue(HelpCenterFeedback request, long feedbackId)
        {
            _helpCenterSubtopicRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var helpCenterDetail = _helpCenterSubtopicRepository.GetSubtopic(request.SubtopicId);
            var userDetail = _appUserRepository.GetUserDataById(request.UserId);
            var description = new StringBuilder();
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Date, UiCultureCode) + ": " + DateTime.Now.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture));
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.HelpCenterTopicTitle, UiCultureCode) + ": " + helpCenterDetail.TopicTitle);
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.HelpCenterSubtopicTitle, UiCultureCode) + ": " + helpCenterDetail.Title);
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.FeedbackText, UiCultureCode) + ": " + request.FeedbackText);
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.ContactInformation, UiCultureCode) + ": " + userDetail.Email);
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.UserName, UiCultureCode) + ": " + userDetail.FullName);
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Customer, UiCultureCode) + ": " + userDetail.CompanyName);
            description.AppendLine(TextResourceManager.GetResource(TextResourceKeys.Url, UiCultureCode) + ": " + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode) + "/administrator/helpcenterfeedback?id=" + feedbackId.ToString(CultureInfo.InvariantCulture));
            var jiraIssue = new JiraIssue
            {
                Summary = TextResourceManager.GetResource(TextResourceKeys.HelpCenterFeedback, UiCultureCode) + ": " + DateTime.Now.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture) + " - " + userDetail.FullName,
                Description = description.ToString(),
                Project = new JiraProject
                {
                    Key = "SCD"
                },
                IssueType = new JiraIssueType
                {
                    Name = "Service"
                }
            };
            const string customerSourceField = "customfield_14613";
            const string productCustomField = "customfield_15895";
            jiraIssue.CustomFields.AddRange(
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
                                Value = "Helpcentrum"
                            }
                        }
                });
            return jiraIssue;
        }

        /// <summary>
        /// Posts the feedback in microsoft teams.
        /// </summary>
        /// <param name="feedbackId">The feedback identifier.</param>
        private void PostFeedbackInMicrosoftTeams(long feedbackId)
        {
            var microsoftTeamsMessage = new MicrosoftTeamsMessage
            {
                Message = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.MicrosoftTeamsFeedbackMessage, UiCultureCode), ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode) + "/administrator/helpcenterfeedback?id=" + feedbackId.ToString(CultureInfo.InvariantCulture))
            };
            var microsoftTeamsConfiguration = new MicrosoftTeamsConfiguration
            {
                BaseUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.MicrosoftTeamsUrlForHelpCenterFeedback, SubSiteCode)
            };
            _microsoftTeamsClient.PostMessage(microsoftTeamsConfiguration, microsoftTeamsMessage);
        }

        #endregion
    }
}
