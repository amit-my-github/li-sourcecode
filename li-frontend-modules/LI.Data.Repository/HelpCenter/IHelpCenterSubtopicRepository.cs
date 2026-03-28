using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.HelpCenter
{
    /// <summary>
    /// Interface for the help center subtopic repository
    /// </summary>
    public interface IHelpCenterSubtopicRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the subtopics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="topicId">The topic identifier.</param>
        /// <returns>Returns subtopics</returns>
        ICollection<HelpCenterSubtopicDTO> GetSubtopics(int startOffset, int pageSize, long topicId);

        /// <summary>
        /// Gets the subtopics.
        /// </summary>
        /// <param name="topicId">The topic identifier.</param>
        /// <param name="showAll">The show all.</param>
        /// <returns>
        /// Returns the subtopics.
        /// </returns>
        ICollection<HelpCenterSubtopicDTO> GetSubtopics(long topicId, bool showAll);

        /// <summary>
        /// Deletes the specified subtopic identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>Returns true if succeed otherwise returns false.</returns>
        void Delete(long subtopicId);

        /// <summary>
        /// Totals the subtopic record.
        /// </summary>
        /// <returns>
        /// return total subtopic count
        /// </returns>
        long GetSubtopicsCount(long topicId);

        /// <summary>
        /// Gets the subtopic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Help center subtopic by identifier.
        /// </returns>
        HelpCenterSubtopicDTO GetSubtopic(long id);

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Return status
        /// </returns>
        bool Save(HelpCenterSubtopic request);

        /// <summary>
        /// Gets the subtopics details for mail.
        /// </summary>
        /// <param name="subtopicIds">The subtopic ids.</param>
        /// <param name="selectOnlyEnabled">if set to true then show only active content.</param>
        /// <returns>
        /// Returns result set that contain subtopic and relation details
        /// </returns>
        DataSet GetSubtopicsDetailsForMail(ICollection<long> subtopicIds, bool selectOnlyEnabled);

        #endregion
    }
}
