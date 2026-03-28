using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.HelpCenter
{
    /// <summary>
    /// Help center step repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IHelpCenterStepRepository" />
    public class HelpCenterStepRepository : RepositoryBase, IHelpCenterStepRepository
    {
        #region Methods

        /// <summary>
        /// Saves the steps data.
        /// </summary>
        /// <param name="stepsData">The steps data.</param>
        public bool Save(HelpCenterStep stepsData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (stepsData.Id > 0)
                {
                    var steps = ctx.HelpCenterSteps.FirstOrDefault(m => m.Id == stepsData.Id);
                    if (steps != null)
                    {
                        steps.SubtopicId = stepsData.SubtopicId;
                        steps.Description = stepsData.Description;
                        steps.SortingPriority = stepsData.SortingPriority;
                        if (stepsData.StepImage != null && stepsData.StepImage.Length > 0)
                            steps.StepImage = stepsData.StepImage;
                        if (stepsData.StepImageContentType != null)
                            steps.StepImageContentType = stepsData.StepImageContentType;
                        steps.IsEnabled = stepsData.IsEnabled;
                        ctx.SaveChanges();
                        return true;
                    }
                }
                else
                {
                    ctx.HelpCenterSteps.Add(stepsData);
                    ctx.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Delete steps image.
        /// </summary>
        /// <param name="stepId">The steps identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool DeleteStepImage(long stepId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var updateRecord = ctx.HelpCenterSteps.FirstOrDefault(item => item.Id == stepId);
                if (updateRecord != null)
                {
                    updateRecord.StepImage = null;
                    updateRecord.StepImageContentType = null;
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Steps details by Id</returns>
        public HelpCenterStep GetStep(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterSteps.FirstOrDefault(item => item.Id == id);
            }
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the steps.
        /// </returns>
        public ICollection<HelpCenterStepDTO> GetSteps(int startOffset, int pageSize, long subtopicId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterSteps.Join(ctx.HelpCenterSubtopics, steps => steps.SubtopicId, subtopics => subtopics.Id, (steps, subtopics) => new { Steps = steps, Subtopics = subtopics })
                    .Where(x => x.Steps.SubtopicId.Equals(subtopicId)).OrderBy(m => m.Steps.SortingPriority).ThenBy(m => m.Steps.Description)
                    .Select(item => new HelpCenterStepDTO { Id = item.Steps.Id, Description = item.Steps.Description, IsEnabled = item.Steps.IsEnabled }).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <param name="showAll">The show all.</param>
        /// <returns>
        /// Returns the steps.
        /// </returns>
        public ICollection<HelpCenterStepDTO> GetSteps(long subtopicId, bool showAll)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.HelpCenterSteps.Where(x => x.SubtopicId == subtopicId);
                if (!showAll)
                {
                    query = query.Where(x => x.IsEnabled);
                }
                return query.OrderBy(x => x.SortingPriority).ThenBy(x => x.Description).Select(item => new HelpCenterStepDTO
                {
                    Id = item.Id,
                    Description = item.Description,
                    StepImageContentType = item.StepImageContentType,
                    StepImage = item.StepImage
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the total record.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the total record.
        /// </returns>
        public int GetTotalRecord(long subtopicId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterSteps
                    .Join(ctx.HelpCenterSubtopics, steps => steps.SubtopicId, subtopics => subtopics.Id, (steps, subtopics) => new { Steps = steps, Subtopics = subtopics }).Count(x => x.Steps.SubtopicId.Equals(subtopicId));
            }
        }

        /// <summary>
        /// Deletes the step by specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void Delete(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var step = ctx.HelpCenterSteps.FirstOrDefault(c => c.Id == id);
                if (step != null)
                {
                    ctx.HelpCenterSteps.Remove(step);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the topic and subtopic title by subtopic identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns help center topic and subtopic title data.
        /// </returns>
        public HelpCenterStepDTO GetTopicAndSubtopicTitleBySubtopicId(long subtopicId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HelpCenterTopics.Join(ctx.HelpCenterSubtopics, topics => topics.Id, subtopics => subtopics.TopicId, (topics, subtopics) => new { Topics = topics, Subtopics = subtopics }).Where(x => x.Subtopics.Id.Equals(subtopicId)).Select(a => new HelpCenterStepDTO { TopicTitle = a.Topics.Title, SubtopicTitle = a.Subtopics.Title }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the steps details for mail.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Return Steps details.
        /// </returns>
        public DataSet GetStepsDetailsForMail(long subtopicId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT CONVERT(BIT, 0) AS IsTopic, CONVERT(BIT, 0) AS IsSubtopic, ST.Title AS SubtopicTitle, CONVERT(BIT, (CASE WHEN S.Id IS NULL THEN 0 ELSE 1 END)) AS IsStep, S.Id AS StepId, S.SubtopicId, S.Description AS StepDescription, NULLIF(S.StepImage,'') AS StepImage, NULLIF(S.StepImageContentType,'') AS StepImageContentType ");
            sqlQuery.Append("FROM HelpCenterStep AS S ");
            sqlQuery.Append("LEFT JOIN HelpCenterSubtopic AS ST ON S.SubtopicId = ST.Id ");
            sqlQuery.Append("WHERE ST.Id = @SubtopicId ORDER BY S.SortingPriority, S.Description ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SubtopicId", subtopicId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
