using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier header repository class.
    /// </summary>
    public class DossierHeaderRepository : RepositoryBase, IDossierHeaderRepository
    {
        #region Methods

        /// <summary>
        /// Gets the name of the sub dossier.
        /// </summary>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        /// <returns>
        /// Returns sub dossier name.
        /// </returns>
        public string GetSubDossierName(long dossierHeaderId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierHeaders.Where(dossierHeader => dossierHeader.ID == dossierHeaderId).Select(dossierHeader => dossierHeader.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier header identifier.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="level">The level.</param>
        /// <returns>
        /// Returns the dossier header identifier.
        /// </returns>
        public long? GetId(string name, int level)
        {
            long? id;
            const string sqlQuery = "select Id from DossierHeader where Name COLLATE SQL_Latin1_General_CP1_CS_AS like @Name and level=@Level";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@Name", name);
                objDb.AddParameter("@Level", level);
                id = (long?)objDb.ExecuteScalar(sqlQuery);
            }
            return id;
        }

        /// <summary>
        /// Adds the specified dossier header.
        /// </summary>
        /// <param name="dossierHeader">The dossier header.</param>
        /// <returns>
        /// Return identifier for inserted data.
        /// </returns>
        public long? Add(DossierHeader dossierHeader)
        {
            long? id = null;
            if (dossierHeader != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.DossierHeaders.Add(dossierHeader);
                    ctx.SaveChanges();
                    id = dossierHeader.ID;
                }
            }
            return id;
        }

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetSubDossierData(long dossierDocId)
        {

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DD.ID,DD.DossierHeaderID,DH.Name AS SubDossierName, (SELECT COUNT (ID) from Alert where MarkDeleted = 0 AND ID IN (SELECT DISTINCT AlertID from DossierHeaderAlertMapping WHERE DossierHeaderID = DD.DossierHeaderID)) AS LinkedAlertCount FROM DossierDoc DD INNER JOIN DossierHeader DH  ON DD.DossierHeaderID=DH.ID AND DD.ID=@DossierDocId LEFT OUTER JOIN DossierHeaderAlertMapping DM ON DH.ID=DM.DossierHeaderID AND DD.DossierID=DM.DossierID LEFT OUTER JOIN Alert A ON DM.AlertID=A.ID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierDocId", dossierDocId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the sub dossier count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="minimumSortingPriority">The minimum sorting priority.</param>
        /// <param name="maximumSortingPriority">The maximum sorting priority.</param>
        /// <returns>
        /// Returns sub dossier count
        /// </returns>
        public int GetSubDossierCount(long dossierId, int minimumSortingPriority, int? maximumSortingPriority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.DossierDocs.Where(x => x.DossierID == dossierId && x.DocType == DossierDocumentType.Header && x.SortingPrio > minimumSortingPriority);
                if (maximumSortingPriority.HasValue && maximumSortingPriority.Value > 0)
                {
                    query = query.Where(x => x.SortingPrio < maximumSortingPriority.Value);
                }
                return query.Select(x => x.ID).Count();
            }
        }

        /// <summary>
        /// Gets the maximum sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns maximum sorting priority
        /// </returns>
        public DataSet GetMaxSortingPriority(long dossierId, long subDossierId)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                const string sql = "SELECT Min(SortingPrio) AS SortingPriority FROM DossierDoc WHERE DossierID=@DossierId and DocType='" + DossierDocumentType.Header + "' and SortingPrio>=(SELECT SortingPrio FROM DossierDoc WHERE ID=@SubDossierId)";
                objDb.AddParameter("@DossierId", dossierId);
                objDb.AddParameter("@SubDossierId", subDossierId);
                return objDb.ExecuteDataSet(sql);
            }
        }

        /// <summary>
        /// Gets the next sub dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="level">The level.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        /// <returns>
        /// Returns next sub dossier id
        /// </returns>
        public long GetNextSubDossierId(long dossierId, long subDossierId, int level, int sortingPriority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierDocs.Join(ctx.DossierHeaders, dossierDoc => dossierDoc.DossierHeaderID, dossierHeader => dossierHeader.ID, (dossierDoc, dossierHeader) => new { dossierDoc, dossierHeader }).Where(item => item.dossierDoc.DossierID == dossierId && item.dossierHeader.Level <= level && item.dossierDoc.DossierHeaderID != subDossierId && item.dossierDoc.SortingPrio > sortingPriority).OrderBy(x => x.dossierDoc.SortingPrio).Select(item => item.dossierDoc.ID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the documents by dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="excludedTagIds">The excluded tag ids.</param>
        /// <param name="includedTagIds">The included tag ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="minSortingPriority">The minimum sorting priority.</param>
        /// <param name="maxSortingPriority">The maximum sorting priority.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns document details
        /// </returns>
        public DataSet GetDocumentsByDossier(long dossierId, ICollection<long> excludedTagIds, ICollection<ICollection<long>> includedTagIds, int userId, int? minSortingPriority, int? maxSortingPriority, ICollection<string> documentIds)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sql = "SELECT * FROM ( ";
                sql += "SELECT DossierDoc.ID, DossierDoc.DocumentID, DossierDoc.DocAddedDate, IsNull(DossierDoc.SortingPrio, 0) AS SortingPrio FROM Dossier INNER JOIN DossierDoc on Dossier.ID=DossierDoc.DossierID ";
                sql += "WHERE Dossier.MarkDeleted=0 AND Dossier.ID=@DossierId AND DossierDoc.DocType IN ('" + DossierDocumentType.ParliamentHistoryLaw + "','" + DossierDocumentType.DocRef + "','" + DossierDocumentType.General + "','" + DossierDocumentType.Source + "','" + DossierDocumentType.Catalog + "') ";
                sql += "UNION ";
                sql += "SELECT DossierDoc.ID, DossierNote.DocumentID, DossierDoc.DocAddedDate, IsNull(DossierDoc.SortingPrio, 0) AS SortingPrio FROM Dossier INNER JOIN DossierDoc on Dossier.ID=DossierDoc.DossierID LEFT OUTER JOIN DossierNote on DossierDoc.DossierNoteID=DossierNote.ID ";
                sql += "WHERE Dossier.MarkDeleted=0 AND Dossier.ID=@DossierId AND DossierDoc.DocType='" + DossierDocumentType.Note + "' AND DossierNote.Status='" + DossierNoteStatus.Processed + "' ";
                sql += ") AS T ";
                var queryFilter = GetTagFilterQuery(excludedTagIds, includedTagIds, objDb);
                var subDossierSortingPriorityFilter = GetSubDossierSortingPriorityFilter(minSortingPriority, maxSortingPriority);
                if (!string.IsNullOrWhiteSpace(subDossierSortingPriorityFilter))
                {
                    queryFilter = !string.IsNullOrWhiteSpace(queryFilter) ? queryFilter + " AND " + subDossierSortingPriorityFilter : subDossierSortingPriorityFilter;
                }
                if (!string.IsNullOrWhiteSpace(queryFilter))
                {
                    sql += "WHERE " + queryFilter;
                }
                sql += " ORDER BY SortingPrio,ID DESC";
                objDb.AddParameter("@DossierId", dossierId);
                objDb.AddParameter("@UserId", userId);
                AddParameter(minSortingPriority, maxSortingPriority, objDb);
                return objDb.ExecuteDataSet(sql);
            }
        }

        /// <summary>
        /// Adds the parameter.
        /// </summary>
        /// <param name="minSortingPriority">The minimum sorting priority.</param>
        /// <param name="maxSortingPriority">The maximum sorting priority.</param>
        /// <param name="objDb">The object database.</param>
        private static void AddParameter(int? minSortingPriority, int? maxSortingPriority, DatabaseHelper objDb)
        {
            if (minSortingPriority.HasValue)
            {
                objDb.AddParameter("@MinimumSortingPriority", minSortingPriority.Value);
            }
            if (maxSortingPriority.HasValue)
            {
                objDb.AddParameter("@MaximumSortingPriority", maxSortingPriority.Value);
            }
        }

        /// <summary>
        /// Gets the sub dossier sorting priority filter.
        /// </summary>
        /// <param name="minimumSortingPriority">The minimum sorting priority.</param>
        /// <param name="maximumSortingPriority">The maximum sorting priority.</param>
        /// <returns>
        /// Returns sub dossier sorting priority
        /// </returns>
        private static string GetSubDossierSortingPriorityFilter(int? minimumSortingPriority, int? maximumSortingPriority)
        {
            var subDossierSortingPriorityFilter = minimumSortingPriority.HasValue ? "SortingPrio >@MinimumSortingPriority" : string.Empty;
            if (maximumSortingPriority.HasValue)
            {
                subDossierSortingPriorityFilter = !string.IsNullOrWhiteSpace(subDossierSortingPriorityFilter) ? subDossierSortingPriorityFilter + " AND " : subDossierSortingPriorityFilter;
                subDossierSortingPriorityFilter += "SortingPrio<@MaximumSortingPriority";
            }
            return subDossierSortingPriorityFilter;
        }

        /// <summary>
        /// Gets the sub dossiers for save alert.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the sub dossiers details for save alert</returns>
        public ICollection<DossierHeaderDTO> GetSubDossiersDetailForSaveAlert(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierHeaders.Join(ctx.DossierDocs, dh => dh.ID, dd => dd.DossierHeaderID, (dh, dd) => new { dh, dd }).Where(x => x.dd.DossierID == dossierId).Select(x => new DossierHeaderDTO { ID = x.dh.ID, Name = x.dh.Name }).OrderBy(f => f.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the tag filter query.
        /// </summary>
        /// <param name="excludedTagIds">The excluded tag ids.</param>
        /// <param name="includedTagIds">The included tag ids.</param>
        /// <param name="objDb">The object database.</param>
        /// <returns>
        /// Returns tag filter query
        /// </returns>
        private static string GetTagFilterQuery(ICollection<long> excludedTagIds, ICollection<ICollection<long>> includedTagIds, DatabaseHelper objDb)
        {
            var tagFilterQuery = string.Empty;
            if (excludedTagIds.HasItem())
            {
                var excludeTagsParam = objDb.AddParameters("et", excludedTagIds.ToList());
                tagFilterQuery = "ID NOT IN (SELECT dossierdocid FROM dossierdoctag WHERE tagid in (" + excludeTagsParam + "))";
            }

            if (includedTagIds.HasItem())
            {
                var multipleClickedTagIds = new List<long>();
                var singleClickedTagIds = new List<long>();
                foreach (var tagIds in includedTagIds)
                {
                    if (tagIds.HasItem() && tagIds.Count > 1)
                    {
                        foreach (var tagId in tagIds)
                        {
                            multipleClickedTagIds.Add(tagId);
                        }
                    }
                    else
                    {
                        singleClickedTagIds.Add(tagIds.First());
                    }
                }
                if (multipleClickedTagIds.HasItem())
                {
                    objDb.AddParameter("@ClickedTagCount", multipleClickedTagIds.Count);
                    tagFilterQuery += !string.IsNullOrWhiteSpace(tagFilterQuery) ? " AND " : string.Empty;
                    tagFilterQuery += " ID IN (Select dossierdocid from (SELECT dossierdocid,COUNT(*) as Total FROM dossierdoctag WHERE tagid in (" + objDb.AddParameters("ct", multipleClickedTagIds.ToList()) + ") GROUP BY dossierdocid) as T where T.Total<=@ClickedTagCount )";
                }
                if (singleClickedTagIds.HasItem())
                {
                    var tagQueries = GetTagFilterQueries(singleClickedTagIds);
                    if (tagQueries.HasItem())
                    {
                        tagFilterQuery += !string.IsNullOrWhiteSpace(tagFilterQuery) ? " AND " : string.Empty;
                        tagFilterQuery += " ID IN (" + string.Join(" INTERSECT ", tagQueries) + ")";
                    }
                }
            }
            return tagFilterQuery;
        }

        /// <summary>
        /// Gets the tag filter queries.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <returns>
        /// Returns tag filter queries
        /// </returns>
        private static ICollection<string> GetTagFilterQueries(ICollection<long> tagIds)
        {
            var tagQueries = new List<string>();
            if (tagIds.HasItem())
            {
                foreach (var tagId in tagIds)
                {
                    tagQueries.Add("SELECT dossierdocid FROM dossierdoctag WHERE tagid =" + tagId.ToString(CultureInfo.InvariantCulture));
                }
            }
            return tagQueries;
        }

        #endregion
    }
}