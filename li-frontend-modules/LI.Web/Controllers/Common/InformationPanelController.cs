using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Model;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Information Panel Controller Class
    /// </summary>
    /// <seealso cref="BaseController" />
    public class InformationPanelController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The topic service proxy
        /// </summary>
        private ITopicServiceProxy _topicServiceProxy;

        /// <summary>
        /// The subtopic service proxy
        /// </summary>
        private ISubtopicServiceProxy _subtopicServiceProxy;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the topic service.
        /// </summary>
        /// <value>
        /// The topic service.
        /// </value>
        public ITopicServiceProxy TopicService
        {
            get { return _topicServiceProxy ?? (_topicServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITopicServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _topicServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the subtopic service.
        /// </summary>
        /// <value>
        /// The subtopic service.
        /// </value>
        public ISubtopicServiceProxy SubtopicService
        {
            get { return _subtopicServiceProxy ?? (_subtopicServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISubtopicServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _subtopicServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }); }
            set { _loggingServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get { return _companyManagementServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }); }
            set { _companyManagementServiceProxy = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Gets the information panel details.
        /// </summary>
        /// <param name="infoPanelTopic">The information panel topic.</param>
        /// <returns>
        /// Returns the information panel details
        /// </returns>
        [HttpPost]
        public JsonResult GetInfoPanelDetails(string infoPanelTopic)
        {
            var infoPanelValues = AppSettingManager.InfoPanelValues;
            var configuredInfoPanelTopicValues = new Dictionary<string, int>();
            if (!string.IsNullOrWhiteSpace(infoPanelValues))
            {
                var infoPanelConfigurations = infoPanelValues.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (infoPanelConfigurations.HasItem())
                {
                    configuredInfoPanelTopicValues = infoPanelConfigurations.Select(item => item.Split(new[] { ':' }, StringSplitOptions.RemoveEmptyEntries)).ToDictionary(s => s[0], s => int.Parse(s[1], CultureInfo.InvariantCulture));
                }
            }
            var response = new InfoPanelResponse();
            var topicId = 0;
            if (configuredInfoPanelTopicValues.HasItem())
            {
                topicId = GetTopicId(infoPanelTopic, configuredInfoPanelTopicValues, UiCultureCode);
            }
            var topicsDetails = TopicService.GetTopics(false);
            var isTopicEnabled = topicsDetails.Where(x => x.Id == topicId).Select(x => x.IsEnabled).FirstOrDefault();
            var subtopicRequest = new SubtopicsRequest
            {
                TopicId = topicId,
                ShowAll = false
            };
            var subtopics = SubtopicService.GetSubtopicsByTopicId(subtopicRequest);
            if (topicId > 0 && subtopics != null && subtopics.SubtopicsList.Count > 0 && isTopicEnabled)
            {
                response.SubtopicList.AddRange(subtopics.SubtopicsList);
                response.TopicTitle = subtopics.TopicTitle;
            }
            else
            {
                if (topicsDetails.HasItem())
                {
                    response.TopicList.AddRange(topicsDetails);
                }
            }
            var helpdeskEmail = CompanyManagementService.GetHelpdeskEmail(SessionManager.CompanyId ?? 0);
            if (!string.IsNullOrWhiteSpace(helpdeskEmail))
            {
                response.HelpdeskEmail = helpdeskEmail;
            }
            LogInfoPanelClick(infoPanelTopic);
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the topic identifier.
        /// </summary>
        /// <param name="topicTitle">The topic title.</param>
        /// <param name="configuredTopicValues">The configured topic values.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns the topic identifier.
        /// </returns>
        private static int GetTopicId(string topicTitle, IDictionary<string, int> configuredTopicValues, string cultureCode)
        {
            var topicId = 0;
            if (configuredTopicValues != null && configuredTopicValues.Count > 0 && !string.IsNullOrWhiteSpace(topicTitle))
            {
                foreach (var key in configuredTopicValues.Keys)
                {
                    if (key.Contains(topicTitle) && key.Contains(cultureCode))
                    {
                        topicId = configuredTopicValues[key];
                        return topicId;
                    }
                }
            }
            return topicId;
        }

        /// <summary>
        /// Logs the information panel click.
        /// </summary>
        /// <param name="infoPanelTopic">The information panel topic.</param>
        private void LogInfoPanelClick(string infoPanelTopic)
        {
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.InfoPanelClick,
                Remarks = "Info Panel was clicked from " + infoPanelTopic.ToLower(CultureInfo.CurrentCulture) + " page",
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                CustomerSegment = SessionManager.CustomerSegment,
                CustomerSegmentUnit = SessionManager.CustomerSegmentUnit
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        #endregion

    }
}