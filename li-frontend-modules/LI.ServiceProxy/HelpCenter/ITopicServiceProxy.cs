using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using System.Collections.Generic;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary>
    /// Interface for topic service proxy
    /// </summary>
    public interface ITopicServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns topics response</returns>
        TopicsResponse GetTopics(TopicsRequest requestData);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="showAll">the show all.</param>
        /// <returns>
        /// Returns the topics.
        /// </returns>
        ICollection<TopicDetail> GetTopics(bool showAll);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void Delete(long id);

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns topic.
        /// </returns>
        Topic GetTopic(long id);

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        string Save(Topic request);

        /// <summary>
        /// Helps the center export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of help center export.
        /// </returns>
        string HelpCenterExport(HelpCenterExportRequest request);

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
