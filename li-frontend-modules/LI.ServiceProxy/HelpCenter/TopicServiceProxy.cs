using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary>
    /// Topic service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="ITopicServiceProxy" />
    public class TopicServiceProxy : ServiceProxyBase, ITopicServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TopicServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public TopicServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/HelpCenter/Topic";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Topics response
        /// </returns>
        public TopicsResponse GetTopics(TopicsRequest requestData)
        {
            return MakeRequest<TopicsResponse, TopicsRequest>("GetTopics", ServiceRequestType.Post, requestData);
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
            var queryParam = new Dictionary<string, string>
            {
                {"showAll", showAll.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<TopicDetail>>("GetTopics", queryParam);
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status of operation.</returns>
        public void Delete(long id)
        {
            MakeRequest<object, long>("Delete", ServiceRequestType.Post, id);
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
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<Topic>("GetTopic", queryParam);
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
            return MakeRequest<string, Topic>("Save", ServiceRequestType.Post, request);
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
            return MakeRequest<string, HelpCenterExportRequest>("HelpCenterExport", ServiceRequestType.Post, request);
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
            var queryParam = new Dictionary<string, string>
            {
                {"searchText", searchText},
                {"showAll", showAll.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<HelpCenterAutoCompleteData>>("GetHelpCenterAutoCompleteList", queryParam);
        }

        #endregion
    }
}
