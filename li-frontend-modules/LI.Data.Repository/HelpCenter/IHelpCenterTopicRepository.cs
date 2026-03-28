using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.HelpCenter
{
    /// <summary>
    /// Interface for the help center topic repository
    /// </summary>
    public interface IHelpCenterTopicRepository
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
        /// Gets the topic.
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="cultureCode">cultureCode the page.</param>
        /// <returns>Returns topics data.</returns>
        ICollection<HelpCenterTopicsDTO> GetTopics(int startOffset, int pageSize, string cultureCode);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="showAll">the show all.</param>
        /// <param name="uiCultureCode">the uiCultureCode.</param>
        /// <returns>
        /// Returns the topics.
        /// </returns>
        ICollection<HelpCenterTopicsDTO> GetTopics(bool showAll, string uiCultureCode);

        /// <summary>
        /// Deletes the specified topics.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void Delete(long id);

        /// <summary>
        /// Totals the record.
        /// </summary>
        /// <returns>
        /// return total topic count
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        long GetTopicsCount();

        /// <summary>
        /// Gets the title by topic identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Return title.
        /// </returns>
        string GetTitleByTopicId(long id);

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Help center topic by identifier.
        /// </returns>
        HelpCenterTopic GetTopic(long id);

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Return status
        /// </returns>
        bool Save(HelpCenterTopic request);

        /// <summary>
        /// Gets the topics details for mail.
        /// </summary>
        /// <param name="topicIds">The topic ids.</param>
        /// <param name="selectOnlyEnabled">if set to true then show only active content.</param>
        /// <returns>
        /// Returns result set that contain topic and relation details
        /// </returns>
        DataSet GetTopicsDetailsForMail(ICollection<long> topicIds, bool selectOnlyEnabled);

        /// <summary>
        /// Gets the help center automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="fetchDisabled">if set to <c>true</c> also fetch disabled topics and subtopics.</param>
        /// <param name="uiCultureCode">the CultureCode for current language.</param>
        /// <returns>
        /// Returns help center automatic complete list
        /// </returns>
        ICollection<HelpCenterAutoCompleteDTO> GetHelpCenterAutoCompleteList(string searchText, bool fetchDisabled, string uiCultureCode);

        #endregion
    }
}
