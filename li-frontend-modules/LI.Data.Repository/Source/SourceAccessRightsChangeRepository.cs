using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Source access rights change repository class
    /// </summary>
    public class SourceAccessRightsChangeRepository : RepositoryBase, ISourceAccessRightsChangeRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified source access rights changes.
        /// </summary>
        /// <param name="sourceAccessRightsChanges">The source access rights changes.</param>
        public void Add(ICollection<Entity.SourceAccessRightsChange> sourceAccessRightsChanges)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.SourceAccessRightsChanges.AsNoTracking();
                foreach (var sourceAccessRightsChange in sourceAccessRightsChanges)
                {
                    ctx.SourceAccessRightsChanges.Add(sourceAccessRightsChange);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the maximum run identifier by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns maximum run identifier.
        /// </returns>
        public long GetMaximumRunId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SourceAccessRightsChanges.Where(x => x.CompanyId == companyId).Select(x => x.RunId).OrderByDescending(x => x).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company wise previous source access rights change.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the company wise previous source access rights change.
        /// </returns>
        public ICollection<SourceAccessRightsChangeDTO> GetSourceAccessRightsChange(long runId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SourceAccessRightsChanges.Where(x => x.RunId == runId && x.CompanyId == companyId).Select(a => new SourceAccessRightsChangeDTO
                {
                    CompanyId = a.CompanyId,
                    Publisher = a.Publisher,
                    Title = a.Title,
                    Source = a.Source,
                    DateAdded = a.DateAdded
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the total run identifier count.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the total run identifier count.
        /// </returns>
        public int GetTotalRunIdCount(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SourceAccessRightsChanges.Where(x => x.CompanyId == companyId).Select(x => x.RunId).Distinct().Count();
            }
        }

        /// <summary>
        /// Gets the minimum run ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the minimum run ids.
        /// </returns>
        public ICollection<long> GetMinimumRunIds(int companyId, int top)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SourceAccessRightsChanges.Where(x => x.CompanyId == companyId).Select(x => x.RunId).OrderBy(x => x).Distinct().Take(top).ToList();
            }
        }

        /// <summary>
        /// Deletes the source access rights change data.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        public void Delete(long runId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sourceAccessRightsChanges = ctx.SourceAccessRightsChanges.Where(item => item.RunId == runId && item.CompanyId == companyId).Select(item => item).ToList();
                foreach (var item in sourceAccessRightsChanges)
                {
                    ctx.SourceAccessRightsChanges.Remove(item);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        public DataSet GetReportPeriods(int companyId, int top)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DISTINCT TOP " + top.ToString(CultureInfo.InvariantCulture) + " RunId, MIN(CONVERT(DATE, DateAdded)) As DateAdded FROM SourceAccessRightsChange WHERE CompanyId=@CompanyId GROUP BY RunId ORDER BY RunId DESC ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }
        /// <summary>
        /// Gets the previous run identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="runId">The run identifier.</param>
        /// <returns>
        /// Returns the previous run identifier.
        /// </returns>
        public long GetPreviousRunId(int companyId, long runId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SourceAccessRightsChanges.Where(x => x.CompanyId == companyId && x.RunId < runId).Select(x => x.RunId).OrderByDescending(x => x).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sourceAccessRightsChanges = ctx.SourceAccessRightsChanges.Where(x => companyIds.Contains(x.CompanyId)).ToList();
                if (sourceAccessRightsChanges.Count > 0)
                {
                    foreach (var sourceAccessRightsChange in sourceAccessRightsChanges)
                    {
                        ctx.SourceAccessRightsChanges.Remove(sourceAccessRightsChange);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
