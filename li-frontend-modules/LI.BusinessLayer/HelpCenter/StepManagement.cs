using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.HelpCenter.Email;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using System;
using System.Linq;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Step management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IStepManagement" />
    public class StepManagement : BusinessBase, IStepManagement
    {
        #region Member variables

        /// <summary>
        /// The help center step repository
        /// </summary>
        private readonly IHelpCenterStepRepository _helpCenterStepRepository;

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
        /// Initializes a new instance of the <see cref="StepManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterStepRepository">The help center step repository.</param>
        /// <param name="helpCenterEmailProvider">The help center email provider.</param>
        /// <param name="log">The log.</param>
        public StepManagement(string subSiteCode, IHelpCenterStepRepository helpCenterStepRepository, IHelpCenterEmailProvider helpCenterEmailProvider, ILogger log)
        {
            _helpCenterStepRepository = helpCenterStepRepository;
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
        /// Deletes the step by specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void Delete(long id)
        {
            _helpCenterStepRepository.Delete(id);
        }

        /// <summary>
        /// Saves the steps.
        /// </summary>
        /// <param name="steps">The steps.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public string Save(StepInformation steps)
        {
            if (steps == null)
            {
                return ResponseStatus.NotFound;
            }
            var stepData = Mapper.Map<StepInformation, Data.Entity.HelpCenterStep>(steps);
            var status = _helpCenterStepRepository.Save(stepData);
            return status ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Deletes the steps image.
        /// </summary>
        /// <param name="stepId">The steps identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteStepImage(long stepId)
        {
            var status = _helpCenterStepRepository.DeleteStepImage(stepId);
            return status ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepId">The identifier.</param>
        /// <returns></returns>
        public StepInformation GetStepById(long stepId)
        {
            var stepsData = _helpCenterStepRepository.GetStep(stepId);
            var stepsDetail = Mapper.Map<Data.Entity.HelpCenterStep, StepInformation>(stepsData);
            return stepsDetail;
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
                _helpCenterStepRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var stepDetails = _helpCenterStepRepository.GetStepsDetailsForMail(request.HelpCenterItems.FirstOrDefault());
                var status = _helpCenterEmailProvider.SendEmail(stepDetails, request.UserId);
                LogUsage(request);
                return status ? ResponseStatus.Success : ResponseStatus.Failure;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Logs the help center.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogUsage(HelpCenterExportRequest request)
        {
            var helpCenterItem = _helpCenterStepRepository.GetTopicAndSubtopicTitleBySubtopicId(request.SubtopicId);
            var helpCenterLog = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = EventType.HelpCenterEmailRequested,
                UserId = request.UserId,
                Topic = helpCenterItem.TopicTitle,
                Subtopic = helpCenterItem.SubtopicTitle,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(helpCenterLog);
        }
      
        #endregion
    }
}
