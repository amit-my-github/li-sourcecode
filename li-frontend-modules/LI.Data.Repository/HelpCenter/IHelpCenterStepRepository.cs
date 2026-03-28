using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.HelpCenter
{
    /// <summary>
    /// Interface for the help center step repository
    /// </summary>
    public interface IHelpCenterStepRepository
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
        /// Saves the steps data.
        /// </summary>
        /// <param name="stepsData">The steps data.</param>
        bool Save(HelpCenterStep stepsData);

        /// <summary>
        /// Delete steps image.
        /// </summary>
        /// <param name="stepId">The steps identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool DeleteStepImage(long stepId);

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Steps details by Id</returns>
        HelpCenterStep GetStep(long id);

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the steps.
        /// </returns>
        ICollection<HelpCenterStepDTO> GetSteps(int startOffset, int pageSize, long subtopicId);

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <param name="showAll">The show all.</param>
        /// <returns>
        /// Returns the steps.
        /// </returns>
        ICollection<HelpCenterStepDTO> GetSteps(long subtopicId, bool showAll);

        /// <summary>
        /// Gets the total record.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the total record.
        /// </returns>
        int GetTotalRecord(long subtopicId);

        /// <summary>
        /// Deletes the step by specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void Delete(long id);

        /// <summary>
        /// Gets the topic and subtopic title by subtopic identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns help center topic and subtopic title data.
        /// </returns>
        HelpCenterStepDTO GetTopicAndSubtopicTitleBySubtopicId(long subtopicId);

        /// <summary>
        /// Gets the steps details for mail.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Return Steps details.
        /// </returns>
        DataSet GetStepsDetailsForMail(long subtopicId);

        #endregion
    }
}
