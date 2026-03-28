using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.HelpCenter
{
    /// <summary>
    /// Help center topic repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IHelpCenterTopicRepository" />
    public class HelpCenterTopicRepository : RepositoryBase, IHelpCenterTopicRepository
    {
        #region Methods

        /// <summary>
        /// Gets the topic.
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="cultureCode">cultureCode the page.</param>
        /// <returns>Returns topics data.</returns>
        public ICollection<HelpCenterTopicsDTO> GetTopics(int startOffset, int pageSize, string cultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.HelpCenterTopics.Where(item => item.CultureCode.Equals(cultureCode));
                return query.OrderBy(x => x.SortingPriority).ThenBy(x => x.Title).Skip(startOffset).Take(pageSize).Select(item => new HelpCenterTopicsDTO
                {
                    Title = item.Title,
                    Id = item.Id,
                    IsEnabled = item.IsEnabled,
                    CultureCode = item.CultureCode,
                    SubtopicCount = ctx.HelpCenterSubtopics.Count(x => x.TopicId == item.Id)
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="showAll">the show all.</param>
        /// <param name="uiCultureCode">the uiCultureCode.</param>
        /// <returns>
        /// Returns the topics.
        /// </returns>
        public ICollection<HelpCenterTopicsDTO> GetTopics(bool showAll, string uiCultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.HelpCenterTopics.Select(h => h);
                if (!showAll)
                {
                    query = query.Where(x => x.IsEnabled && x.CultureCode.Equals(uiCultureCode));
                }
                else
                {
                    query = query.Where(x => x.CultureCode.Equals(uiCultureCode));
                }
                return query.OrderBy(x => x.SortingPriority).ThenBy(x => x.Title).Select(item => new HelpCenterTopicsDTO
                {
                    Id = item.Id,
                    Title = item.Title,
                    Icon = item.Icon,
                    IsEnabled = item.IsEnabled
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the title by topic identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns topic by id.</returns>
        public HelpCenterTopic GetTopic(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterTopics.FirstOrDefault(x => x.Id == id);
            }
        }

        /// <summary>
        /// Gets the title by topic identifier.
        /// Deletes the specified topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void Delete(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var topic = ctx.HelpCenterTopics.FirstOrDefault(c => c.Id == id);
                if (topic != null)
                {
                    ctx.HelpCenterTopics.Remove(topic);
                    ctx.SaveChanges();

                }
            }
        }

        /// <summary>
        /// Totals the record.
        /// </summary>
        /// <returns>
        /// return total topic count
        /// </returns>
        public long GetTopicsCount()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterTopics.Count();
            }
        }

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Return title.
        /// </returns>
        public string GetTitleByTopicId(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterTopics.FirstOrDefault(x => x.Id == id)?.Title;
            }
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Return status
        /// </returns>
        public bool Save(HelpCenterTopic request)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (request.Id > 0)
                {
                    var helpCenterTopics = ctx.HelpCenterTopics.FirstOrDefault(x => x.Id == request.Id);
                    if (helpCenterTopics != null)
                    {
                        helpCenterTopics.Title = request.Title;
                        helpCenterTopics.Description = request.Description;
                        helpCenterTopics.Icon = request.Icon;
                        helpCenterTopics.SortingPriority = request.SortingPriority;
                        helpCenterTopics.IsEnabled = request.IsEnabled;
                        helpCenterTopics.CultureCode = request.CultureCode;
                        ctx.SaveChanges();
                        return true;
                    }
                }
                else
                {
                    ctx.HelpCenterTopics.Add(request);
                    ctx.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Gets the topics Details for mail.
        /// </summary>
        /// <param name="topicIds">The topic ids.</param>
        /// <param name="selectOnlyEnabled">if set to true then show only active content.</param>
        /// <returns>
        /// Returns result set that contain topic and relation details
        /// </returns>
        public DataSet GetTopicsDetailsForMail(ICollection<long> topicIds, bool selectOnlyEnabled)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CONVERT(BIT, (CASE WHEN T.Id IS NULL THEN 0 ELSE 1 END)) AS IsTopic, T.Id AS TopicId, T.Title AS TopicTitle, T.Description AS TopicDescription, ");
            sqlQuery.Append("CONVERT(BIT, (CASE WHEN ST.Id IS NULL THEN 0 ELSE 1 END)) AS IsSubtopic, ST.Id AS SubtopicId, ST.Url AS SubtopicUrl, ST.Title AS SubtopicTitle, ST.Description AS SubtopicDescription, ");
            sqlQuery.Append("CONVERT(BIT, (CASE WHEN S.Id IS NULL THEN 0 ELSE 1 END)) AS IsStep, S.Id AS StepId, S.Description AS StepDescription, NULLIF(S.StepImage,'') AS StepImage, NULLIF(S.StepImageContentType,'') AS StepImageContentType ");
            sqlQuery.Append("FROM HelpCenterTopic AS T ");
            sqlQuery.Append("LEFT JOIN HelpCenterSubtopic AS ST ON T.Id = ST.TopicId ");
            sqlQuery.Append("LEFT JOIN HelpCenterStep AS S ON ST.Id = S.SubtopicId ");
            sqlQuery.Append("WHERE T.Id IN ({0}) ");
            if (selectOnlyEnabled)
            {
                sqlQuery.Append("AND ST.IsEnabled = 1 AND S.IsEnabled = 1 ");
            }
            sqlQuery.Append("ORDER BY T.SortingPriority, T.Title, ST.SortingPriority, ST.Title, S.SortingPriority, S.Description ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var ids = objDb.AddParameters("t", topicIds.ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), ids));
            }
        }

        /// <summary>
        /// Gets the help center automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="fetchDisabled">if set to <c>true</c> also fetch disabled topics and subtopics.</param>
        /// <param name="uiCultureCode">the CultureCode for current language.</param>
        /// <returns>
        /// Returns help center automatic complete list
        /// </returns>
        public ICollection<HelpCenterAutoCompleteDTO> GetHelpCenterAutoCompleteList(string searchText, bool fetchDisabled, string uiCultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.HelpCenterSubtopics.Join(ctx.HelpCenterTopics, subtopics => subtopics.TopicId, topics => topics.Id, (subtopic, topic) => new { Subtopic = subtopic, Topic = topic })
                    .Where(x => x.Topic.CultureCode.Equals(uiCultureCode) && (x.Topic.Title + " - " + x.Subtopic.Title).Contains(searchText));
                if (!fetchDisabled)
                {
                    query = query.Where(x => x.Topic.IsEnabled && x.Subtopic.IsEnabled);
                }
                return query.OrderBy(m => m.Topic.Title).ThenBy(m => m.Subtopic.Title).Select(item => new HelpCenterAutoCompleteDTO { TopicId = item.Topic.Id, TopicName = item.Topic.Title, SubtopicId = item.Subtopic.Id, SubtopicName = item.Subtopic.Title }).ToList();
            }
        }

        #endregion
    }
}
