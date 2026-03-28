using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.HelpCenter.Email;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using System;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Topic management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="TopicManagement" />
    public class TopicManagement : BusinessBase, ITopicManagement
    {
        #region Member variables

        /// <summary>
        /// The help center topic repository
        /// </summary>
        private readonly IHelpCenterTopicRepository _helpCenterTopicRepository;

        /// <summary>
        /// The help center email provider
        /// </summary>
        private readonly IHelpCenterEmailProvider _helpCenterEmailProvider;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TopicManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterTopicRepository">The help center topic repository.</param>
        /// <param name="helpCenterEmailProvider">The help center email provider.</param>
        /// <param name="log">The log.</param>
        public TopicManagement(string subSiteCode, IHelpCenterTopicRepository helpCenterTopicRepository, IHelpCenterEmailProvider helpCenterEmailProvider, ILogger log)
        {
            _helpCenterTopicRepository = helpCenterTopicRepository;
            _helpCenterEmailProvider = helpCenterEmailProvider;
            _log = log;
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
            _helpCenterEmailProvider.SubSiteCode = subSiteCode;
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _helpCenterEmailProvider.UiCultureCode = uiCultureCode;
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Deletes the specified topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public void Delete(long id)
        {
            _helpCenterTopicRepository.Delete(id);
        }

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns topic.
        /// </returns>
        public Topic GetTopic(long id)
        {
            var topicData = _helpCenterTopicRepository.GetTopic(id);
            return Mapper.Map<HelpCenterTopic, Topic>(topicData);
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public string Save(Topic request)
        {
            if (request == null)
            {
                return ResponseStatus.NotFound;
            }
            var content = Mapper.Map<Topic, HelpCenterTopic>(request);
            var status = _helpCenterTopicRepository.Save(content);
            return status ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Helps the center export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of help center export.
        /// </returns>
        public string HelpCenterExport(HelpCenterExportRequest request)
        {
            if (request != null)
            {
                _helpCenterTopicRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var topicDetails = _helpCenterTopicRepository.GetTopicsDetailsForMail(request.HelpCenterItems, !request.ShowAll);
                var status = _helpCenterEmailProvider.SendEmail(topicDetails, request.UserId);
                foreach (var topicId in request.HelpCenterItems)
                {
                    request.TopicId = topicId;
                    LogHelpCenterUsage(request);
                }
                return status ? ResponseStatus.Success : ResponseStatus.Failure;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Logs the help center.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogHelpCenterUsage(HelpCenterExportRequest request)
        {
            var topicTitle = _helpCenterTopicRepository.GetTitleByTopicId(request.TopicId);
            var helpCenterLog = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = EventType.HelpCenterEmailRequested,
                UserId = request.UserId,
                Topic = topicTitle,
                Subtopic = null,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(helpCenterLog);
        }

        #endregion
    }
}
