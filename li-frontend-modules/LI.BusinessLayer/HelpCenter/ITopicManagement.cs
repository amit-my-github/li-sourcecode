using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Interface for the topic management
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ITopicManagement : IBusinessBase
    {
        #region Methods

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
        /// Returns topic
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

        #endregion
    }
}
