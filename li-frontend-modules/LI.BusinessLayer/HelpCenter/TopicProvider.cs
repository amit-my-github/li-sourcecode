using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using System.Collections.Generic;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Topic List Provider class
    /// </summary>
    public class TopicProvider : BusinessBase, ITopicProvider
    {
        #region Member variables

        /// <summary>
        /// The help center topic repository
        /// </summary>
        private readonly IHelpCenterTopicRepository _helpCenterTopicRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TopicProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterTopicRepository">The help center topic repository.</param>
        public TopicProvider(string subSiteCode, IHelpCenterTopicRepository helpCenterTopicRepository)
        {
            _helpCenterTopicRepository = helpCenterTopicRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="topicsListRequest">The topics list request.</param>
        /// <returns>
        /// Returns topics response
        /// </returns>
        public TopicsResponse GetTopics(TopicsRequest topicsListRequest)
        {
            var response = new TopicsResponse();
            if (topicsListRequest == null)
            {
                return null;
            }
            var getTopics = _helpCenterTopicRepository.GetTopics(topicsListRequest.StartOffset, ConfigurationParameter.PageSizeForAdminModule, topicsListRequest.CultureCode);
            response.TotalResults = _helpCenterTopicRepository.GetTopicsCount();
            if (getTopics.HasItem())
            {
                response.TopicsList.AddRange(Mapper.Map<ICollection<HelpCenterTopicsDTO>, ICollection<TopicDetail>>(getTopics));
            }
            return response;
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="showAll">the show all.</param>
        /// <returns>
        /// Returns the topics.
        /// </returns>
        public ICollection<TopicDetail> GetTopics(bool showAll)
        {
            return Mapper.Map<ICollection<HelpCenterTopicsDTO>, ICollection<TopicDetail>>(_helpCenterTopicRepository.GetTopics(showAll, UiCultureCode));
        }

        /// <summary>
        /// Gets the help center automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="showAll">if set to <c>true</c> show all.</param>
        /// <returns>
        /// Returns help center automatic complete list
        /// </returns>
        public ICollection<HelpCenterAutoCompleteData> GetHelpCenterAutoCompleteList(string searchText, bool showAll)
        {
            var responseItems = new List<HelpCenterAutoCompleteData>();
            var autoCompleteData = _helpCenterTopicRepository.GetHelpCenterAutoCompleteList(searchText, showAll, UiCultureCode);
            if (autoCompleteData.HasItem())
            {
                responseItems.AddRange(Mapper.Map<ICollection<HelpCenterAutoCompleteDTO>, ICollection<HelpCenterAutoCompleteData>>(autoCompleteData));
            }
            return responseItems;
        }

        #endregion
    }
}
