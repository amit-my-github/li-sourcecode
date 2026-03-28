using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.HelpCenter;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.HelpCenter;
using System.Collections.Generic;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Subtopics provider class.
    /// </summary>
    public class SubtopicProvider : BusinessBase, ISubtopicProvider
    {

        #region Member variables

        /// <summary>
        /// The subtopics repository
        /// </summary>
        private readonly IHelpCenterSubtopicRepository _helpCenterSubtopicRepository;

        /// <summary>
        /// The help center topic repository
        /// </summary>
        private readonly IHelpCenterTopicRepository _helpCenterTopicRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubtopicProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterSubtopicRepository">The help center subtopic repository.</param>
        /// <param name="helpCenterTopicRepository">The help center topic repository.</param>
        public SubtopicProvider(string subSiteCode, IHelpCenterSubtopicRepository helpCenterSubtopicRepository, IHelpCenterTopicRepository helpCenterTopicRepository)
        {
            _helpCenterSubtopicRepository = helpCenterSubtopicRepository;
            _helpCenterTopicRepository = helpCenterTopicRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the subtopics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the subtopics list.
        /// </returns>
        public SubtopicsListResponse GetSubtopics(SubtopicsRequest request)
        {
            var response = new SubtopicsListResponse();
            if (request != null)
            {
                response.TotalResults = _helpCenterSubtopicRepository.GetSubtopicsCount(request.TopicId);
                var subtopicProvider = _helpCenterSubtopicRepository.GetSubtopics(request.StartOffset, ConfigurationParameter.PageSizeForAdminModule, request.TopicId);
                response.SubtopicsList.AddRange(Mapper.Map<ICollection<HelpCenterSubtopicDTO>, ICollection<SubtopicDetail>>(subtopicProvider));
            }
            return response;
        }

        /// <summary>
        /// Gets the subtopics by topic identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Subtopics list response
        /// </returns>
        public SubtopicsListResponse GetSubtopicsByTopicId(SubtopicsRequest request)
        {
            var response = new SubtopicsListResponse();
            if (request != null)
            {
                var subtopics = _helpCenterSubtopicRepository.GetSubtopics(request.TopicId, request.ShowAll);
                var topic = _helpCenterTopicRepository.GetTopic(request.TopicId);
                if (topic != null)
                {
                    response.TopicDescription = topic.Description;
                    response.TopicTitle = topic.Title;
                }
                response.SubtopicsList.AddRange(Mapper.Map<ICollection<HelpCenterSubtopicDTO>, ICollection<SubtopicDetail>>(subtopics));
            }
            return response;
        }

        #endregion
    }
}
