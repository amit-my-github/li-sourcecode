using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.HelpCenter.Email;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using System;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Subtopic management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISubtopicManagement" />
    public class SubtopicManagement : BusinessBase, ISubtopicManagement
    {
        #region Member variables

        /// <summary>
        /// The help center subtopic repository
        /// </summary>
        private readonly IHelpCenterSubtopicRepository _helpCenterSubtopicRepository;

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
        /// Initializes a new instance of the <see cref="SubtopicManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterSubtopicRepository">The help center subtopic repository.</param>
        /// <param name="helpCenterTopicRepository">The help center topic repository.</param>
        /// <param name="helpCenterEmailProvider">The help center email provider.</param>
        /// <param name="log">The log.</param>

        public SubtopicManagement(string subSiteCode, IHelpCenterSubtopicRepository helpCenterSubtopicRepository, IHelpCenterTopicRepository helpCenterTopicRepository, IHelpCenterEmailProvider helpCenterEmailProvider, ILogger log)
        {
            _helpCenterSubtopicRepository = helpCenterSubtopicRepository;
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
        /// Deletes the specified subtopic identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns true if succeed;else false.
        /// </returns>
        public void Delete(long subtopicId)
        {
            _helpCenterSubtopicRepository.Delete(subtopicId);
        }

        /// <summary>
        /// Gets the subtopic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Return subtopic.
        /// </returns>
        public Subtopic GetSubtopic(long id)
        {
            var subtopicData = _helpCenterSubtopicRepository.GetSubtopic(id);
            return Mapper.Map<HelpCenterSubtopicDTO, Subtopic>(subtopicData);
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public string Save(Subtopic request)
        { 
            if (request == null)
            {
                return ResponseStatus.NotFound;
            }
            var subtopic = Mapper.Map<Subtopic, HelpCenterSubtopic>(request);
            var status = _helpCenterSubtopicRepository.Save(subtopic);
            return status ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the title by topic identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Return title.
        /// </returns>
        public string GetTitleByTopicId(long id)
        {
            return _helpCenterTopicRepository.GetTitleByTopicId(id);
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
                _helpCenterSubtopicRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var subtopicDetails = _helpCenterSubtopicRepository.GetSubtopicsDetailsForMail(request.HelpCenterItems, !request.ShowAll);
                var status = _helpCenterEmailProvider.SendEmail(subtopicDetails, request.UserId);
                var topicTitle = _helpCenterTopicRepository.GetTopic(request.TopicId).Title;
                foreach (var subTopicId in request.HelpCenterItems)
                {
                    request.SubtopicId = subTopicId;
                    LogHelpCenterUsage(request, topicTitle);
                }
                return status ? ResponseStatus.Success : ResponseStatus.Failure;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Logs the help center.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="topicTitle">The title of the topic.</param>
        private void LogHelpCenterUsage(HelpCenterExportRequest request, string topicTitle)
        {
            var subtopic = _helpCenterSubtopicRepository.GetSubtopic(request.SubtopicId);
            var helpCenterLog = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = EventType.HelpCenterEmailRequested,
                UserId = request.UserId,
                Topic = topicTitle,
                Subtopic = subtopic.Title,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(helpCenterLog);
        }

        #endregion
    }
}
