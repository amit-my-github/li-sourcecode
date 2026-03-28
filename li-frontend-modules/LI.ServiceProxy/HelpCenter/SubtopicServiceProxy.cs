using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary>
    /// Subtopic service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="ISubtopicServiceProxy" />
    public class SubtopicServiceProxy : ServiceProxyBase, ISubtopicServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubtopicServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SubtopicServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/HelpCenter/Subtopic";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns subtopics list.
        /// </returns>
        public SubtopicsListResponse GetSubtopics(SubtopicsRequest requestData)
        {
            return MakeRequest<SubtopicsListResponse, SubtopicsRequest>("GetSubtopics", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        ///  Returns status.
        /// </returns>
        public void Delete(long subtopicId)
        {
            MakeRequest<object, long>("DeleteSubtopic", ServiceRequestType.Post, subtopicId);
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
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<Subtopic>("GetSubtopic", queryParam);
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
            return MakeRequest<string, Subtopic>("Save", ServiceRequestType.Post, request);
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
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetTitleByTopicId", queryParam);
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
        /// Gets the subtopics by topic identifier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Subtopics response
        /// </returns>
        public SubtopicsListResponse GetSubtopicsByTopicId(SubtopicsRequest requestData)
        {
            return MakeRequest<SubtopicsListResponse, SubtopicsRequest>("GetSubtopicsByTopicId", ServiceRequestType.Post, requestData);
        }

        #endregion
    }
}

