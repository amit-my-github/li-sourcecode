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
    /// Help center Subtopic repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IHelpCenterSubtopicRepository" />
    public class HelpCenterSubtopicRepository : RepositoryBase, IHelpCenterSubtopicRepository
    {
        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <returns> Returns subtopics</returns>
        public ICollection<HelpCenterSubtopicDTO> GetSubtopics(int startOffset, int pageSize, long topicId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterSubtopics.Where(x => x.TopicId == topicId).OrderBy(m => m.SortingPriority).Skip(startOffset).Take(pageSize).Select(item => new HelpCenterSubtopicDTO
                {
                    Title = item.Title,
                    Id = item.Id,
                    StepsCount = ctx.HelpCenterSteps.Count(x => x.SubtopicId == item.Id),
                    IsEnabled = item.IsEnabled,
                    TopicId = topicId,
                    Url =item.Url,
                    AllowInNewTab = item.AllowInNewTab
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the subtopics.
        /// </summary>
        /// <param name="topicId">The topic identifier.</param>
        /// <param name="showAll">The show all.</param>
        /// <returns>
        /// Returns the subtopics.
        /// </returns>
        public ICollection<HelpCenterSubtopicDTO> GetSubtopics(long topicId, bool showAll)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.HelpCenterSubtopics.Where(x => x.TopicId == topicId);
                if (!showAll)
                {
                    query = query.Where(x => x.IsEnabled);
                }
                return query.OrderBy(x => x.SortingPriority).ThenBy(x => x.Title).Select(item => new HelpCenterSubtopicDTO
                {
                    Id = item.Id,
                    Title = item.Title,
                    Icon = item.Icon,
                    Url = item.Url,
                    AllowInNewTab = item.AllowInNewTab,
                    TopicId = item.TopicId
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the subtopic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Help center subtopic by identifier.
        /// </returns>
        public HelpCenterSubtopicDTO GetSubtopic(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterSubtopics.Join(ctx.HelpCenterTopics, st => st.TopicId, t => t.Id, (st, t) => new { Subtopic = st, Topic = t }).Where(x => x.Subtopic.Id == id).Select(x => new HelpCenterSubtopicDTO
                {
                    Id = x.Subtopic.Id,
                    Title = x.Subtopic.Title,
                    TopicId = x.Subtopic.TopicId,
                    Description = x.Subtopic.Description,
                    Icon = x.Subtopic.Icon,
                    SortingPriority = x.Subtopic.SortingPriority,
                    IsEnabled = x.Subtopic.IsEnabled,
                    TopicTitle = x.Topic.Title,
                    Url = x.Subtopic.Url,
                    AllowInNewTab = x.Subtopic.AllowInNewTab
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the specified subtopic identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>Returns true if succeed otherwise returns false.</returns>
        public void Delete(long subtopicId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var content = ctx.HelpCenterSubtopics.FirstOrDefault(c => c.Id == subtopicId);
                if (content != null)
                {
                    ctx.HelpCenterSubtopics.Remove(content);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Totals the subtopic record.
        /// </summary>
        /// <returns>
        /// return total subtopic count
        /// </returns>
        public long GetSubtopicsCount(long topicId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterSubtopics.Count(c => c.TopicId == topicId);
            }
        }

        ///<summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Return status
        /// </returns>

        public bool Save(HelpCenterSubtopic request)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (request.Id > 0)
                {
                    var helpCenterSubtopics = ctx.HelpCenterSubtopics.FirstOrDefault(x => x.Id == request.Id);
                    if (helpCenterSubtopics != null)
                    {
                        helpCenterSubtopics.Title = request.Title;
                        helpCenterSubtopics.Description = request.Description;
                        helpCenterSubtopics.Icon = request.Icon;
                        helpCenterSubtopics.SortingPriority = request.SortingPriority;
                        helpCenterSubtopics.IsEnabled = request.IsEnabled;
                        helpCenterSubtopics.Url = request.Url;
                        helpCenterSubtopics.AllowInNewTab = request.AllowInNewTab;
                        ctx.SaveChanges();
                        return true;
                    }
                }
                else
                {
                    ctx.HelpCenterSubtopics.Add(request);
                    ctx.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Gets the subtopics details for mail.
        /// </summary>
        /// <param name="subtopicIds">The subtopic ids.</param>
        /// <param name="selectOnlyEnabled">if set to true then show only active content.</param>
        /// <returns>
        /// Returns result set that contain subtopic and relation details
        /// </returns>
        public DataSet GetSubtopicsDetailsForMail(ICollection<long> subtopicIds, bool selectOnlyEnabled)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CONVERT(BIT, 0) AS IsTopic, CONVERT(BIT, (CASE WHEN ST.Id IS NULL THEN 0 ELSE 1 END)) AS IsSubtopic, ST.Url AS SubtopicUrl, ST.Id AS SubtopicId, ST.Title AS SubtopicTitle, ST.Description AS SubtopicDescription, ");
            sqlQuery.Append("CONVERT(BIT, (CASE WHEN S.Id IS NULL THEN 0 ELSE 1 END)) AS IsStep, S.Id AS StepId, S.Description AS StepDescription, NULLIF(S.StepImage,'') AS StepImage, NULLIF(S.StepImageContentType,'') AS StepImageContentType ");
            sqlQuery.Append("FROM HelpCenterSubtopic AS ST ");
            sqlQuery.Append("LEFT JOIN HelpCenterStep AS S ON ST.Id = S.SubtopicId ");
            sqlQuery.Append("LEFT JOIN HelpCenterTopic AS T ON T.Id = ST.TopicId ");
            sqlQuery.Append("WHERE ST.Id IN ({0}) ");
            if (selectOnlyEnabled)
            {
                sqlQuery.Append("AND S.IsEnabled = 1 ");
            }
            sqlQuery.Append(" ORDER BY ST.SortingPriority, ST.Title ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var ids = objDb.AddParameters("st", subtopicIds.ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), ids));
            }
        }

        #endregion
    }
}
