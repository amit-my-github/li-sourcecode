using LI.Model.BusinessModel.HelpCenter;
using System.Collections.Generic;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Interface for the topic list provider.
    /// </summary>
    public interface ITopicProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="topicsListRequest">The topics list request.</param>
        /// <returns>
        /// Returns the topics
        /// </returns>
        TopicsResponse GetTopics(TopicsRequest topicsListRequest);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="showAll">the show all.</param>
        /// <returns>
        /// Returns the topics.
        /// </returns>
        ICollection<TopicDetail> GetTopics(bool showAll);

        /// <summary>
        /// Gets the help center automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="showAll">if set to <c>true</c> show all.</param>
        /// <returns>
        /// Returns help center automatic complete list
        /// </returns>
        ICollection<HelpCenterAutoCompleteData> GetHelpCenterAutoCompleteList(string searchText, bool showAll);

        #endregion
    }
}
