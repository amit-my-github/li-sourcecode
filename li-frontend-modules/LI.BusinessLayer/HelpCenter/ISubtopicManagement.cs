using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Interface for the subtopic management
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISubtopicManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the specified topic identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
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

        #endregion
    }
}
