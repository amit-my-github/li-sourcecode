using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary>
    /// Interface for subtopic service proxy
    /// </summary>
    public interface ISubtopicServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns subtopics list.
        /// </returns>
        SubtopicsListResponse GetSubtopics(SubtopicsRequest requestData);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        void Delete(long subtopicId);

        /// <summary>
        /// Gets the subtopic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Return subtopic.
        /// </returns>
        Subtopic GetSubtopic(long id);

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        string Save(Subtopic request);


        /// <summary>
        /// Gets the title by topic identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Return title.
        /// </returns>
        string GetTitleByTopicId(long id);

        /// <summary>
        /// Helps the center export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of help center export.
        /// </returns>
        string HelpCenterExport(HelpCenterExportRequest request);
        
        /// <summary>
        /// Gets the subtopics by topic identifier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Subtopics response
        /// </returns>
        SubtopicsListResponse GetSubtopicsByTopicId(SubtopicsRequest requestData);

        #endregion
    }
}
