using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Step provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IStepProvider" />
    public class StepProvider : BusinessBase, IStepProvider
    {
        #region Member variables

        /// <summary>
        /// The help center step repository
        /// </summary>
        private readonly IHelpCenterStepRepository _helpCenterStepRepository;

        /// <summary>
        /// The help center subtopic repository
        /// </summary>
        private readonly IHelpCenterSubtopicRepository _helpCenterSubtopicRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="StepProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterStepRepository">The help center step repository.</param>
        /// <param name="helpCenterSubtopicRepository">The help center subtopic repository.</param>
        /// <param name="log">The log.</param>
        public StepProvider(string subSiteCode, IHelpCenterStepRepository helpCenterStepRepository, IHelpCenterSubtopicRepository helpCenterSubtopicRepository, ILogger log)
        {
            _helpCenterStepRepository = helpCenterStepRepository;
            _helpCenterSubtopicRepository = helpCenterSubtopicRepository;
            _log = log;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the step breadcrumb.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the step breadcrumb
        /// </returns>
        public StepBreadcrumb GetStepBreadcrumb(long subtopicId)
        {
            var titles = _helpCenterStepRepository.GetTopicAndSubtopicTitleBySubtopicId(subtopicId);
            if (titles != null)
            {
                return new StepBreadcrumb
                {
                    TopicTitle = titles.TopicTitle,
                    SubtopicTitle = titles.SubtopicTitle
                };
            }
            return null;
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepListRequest">The step list request.</param>
        /// <returns>
        /// Returns Step list response
        /// </returns>
        public StepResponse GetSteps(StepRequest stepListRequest)
        {
            if (stepListRequest == null)
            {
                return null;
            }
            var steps = _helpCenterStepRepository.GetSteps(stepListRequest.StartOffset, ConfigurationParameter.PageSizeForAdminModule, stepListRequest.SubtopicId);
            var responseResult = new List<StepDetail>();
            if (steps.HasItem())
            {
                responseResult.AddRange(Mapper.Map<ICollection<HelpCenterStepDTO>, ICollection<StepDetail>>(steps));
            }
            var response = new StepResponse
            {
                TotalResults = _helpCenterStepRepository.GetTotalRecord(stepListRequest.SubtopicId)
            };
            response.Steps.AddRange(responseResult);
            return response;
        }

        /// <summary>
        /// Gets the steps by subtopic identifier.
        /// </summary>
        /// <param name="stepRequest">The step request.</param>
        /// <returns>
        /// Returns Step response
        /// </returns>
        public StepResponse GetStepsBySubtopicId(StepRequest stepRequest)
        {
            if (stepRequest == null)
            {
                return null;
            }
            var subtopic = _helpCenterSubtopicRepository.GetSubtopic(stepRequest.SubtopicId);
            var response = new StepResponse
            {
                TopicTitle = subtopic.TopicTitle,
                SubtopicTitle = subtopic.Title,
                SubtopicDescription = subtopic.Description
            };
            var steps = _helpCenterStepRepository.GetSteps(stepRequest.SubtopicId, stepRequest.ShowAll);
            if (steps.HasItem())
            {
                response.Steps.AddRange(Mapper.Map<ICollection<HelpCenterStepDTO>, ICollection<StepDetail>>(steps));
            }
            LogHelpCenterUsage(stepRequest);
            return response;
        }

        /// <summary>
        /// Logs the help center.
        /// </summary>
        /// <param name="stepRequest">The step request.</param>
        private void LogHelpCenterUsage(StepRequest stepRequest)
        {
            var subtopic = _helpCenterSubtopicRepository.GetSubtopic(stepRequest.SubtopicId);
            var helpCenterLog = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = EventType.HelpCenterDetailViewed,
                UserId = stepRequest.UserId,
                Topic = subtopic.TopicTitle,
                Subtopic = subtopic.Title,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(helpCenterLog);
        }

        #endregion
    }
}
