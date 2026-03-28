using DossierNoteUrlFixer.Logging;
using LI.DataAccess;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;

namespace DossierNoteUrlFixer
{
    /// <summary>
    /// Database lookup fixer class
    /// </summary>
    public class DatabaseLookupFixer : ILookupFixer
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The crab manager
        /// </summary>
        private readonly ICrabManager _crabManager;
        
        #endregion

        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseLookupFixer"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="crabManager">The crab manager.</param>
        public DatabaseLookupFixer(ILogger logger, ISolrSearcher solrSearcher, ICrabManager crabManager)
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
            _crabManager = crabManager;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Fixes the by batabase lookup.
        /// </summary>
        /// <param name="processedNoteIds">The processed note ids.</param>
        public void Run(List<long> processedNoteIds)
        {
            var pendingNotes = GetPendingNotes();
            if (pendingNotes != null && pendingNotes.Tables.Count > 0 && pendingNotes.Tables[0].Rows.Count > 0)
            {
                _logger.Info(new LogData { Message = string.Format("Total {0} pending note(s) found.", pendingNotes.Tables[0].Rows.Count) });
                var batchRecords = new List<DossierNoteBatchRecord>();
                foreach (DataRow note in pendingNotes.Tables[0].Rows)
                {
                    if (!IsDocumentExist(note["UuId"].ToString()))
                    {
                        if (!processedNoteIds.Contains(Convert.ToInt64(note["ID"])))
                        {
                            var record = new DossierNoteBatchRecord
                            {
                                DossierNoteId = Convert.ToInt64(note["ID"]),
                                ActionType = "UPLOAD",
                                CompanyId = Convert.ToInt32(note["CompID"]),
                                CompanyName = note["CompanyName"].ToString(),
                                UserId = Convert.ToInt32(note["UserId"]),
                                UserEmail = note["Email"].ToString(),
                                DossierId = Convert.ToInt64(note["DossierId"]),
                                AccessCode = CommonFunctions.GetAccessCode(Convert.ToInt64(note["DossierId"]), Convert.ToInt32(note["UserId"]), Convert.ToBoolean(note["IsPublic"])),
                                Url = CommonFunctions.GetUrl(note["UuId"].ToString()),
                                Title = note["Title"].ToString().Trim(),
                                Text = CommonFunctions.RemoveHtml(note["Text"].ToString().Trim())
                            };
                            batchRecords.Add(record);
                            processedNoteIds.Add(Convert.ToInt64(note["ID"]));
                        }
                        else
                        {
                            _logger.Info(new LogData { Message = string.Format("NoteId={0} is already processed.", note["ID"]) });
                        }
                    }
                    else
                    {
                        _logger.Info(new LogData { Message = string.Format("Note with UuId={0} already exists in solr.", note["UuId"]) });
                    }
                }
                if (batchRecords.Count > 0)
                {
                    _crabManager.Update(batchRecords);
                }
            }
            else
            {
                _logger.Info(new LogData { Message = "No pending note found for processing." });
            }
        }

        /// <summary>
        /// Gets the pending notes.
        /// </summary>
        /// <returns>
        /// Returns pending notes
        /// </returns>
        private DataSet GetPendingNotes()
        {
            var sql = "SELECT DossierNote.*, AppUser.Email, AppUser.CompID, Company.Name AS CompanyName, ISNULL(SDoc.DossierID, ADoc.DossierID) AS DossierId FROM DossierNote ";
            sql += "INNER JOIN AppUser ON AppUser.UserID=DossierNote.UserID ";
            sql += "INNER JOIN Company ON AppUser.CompID=Company.CompID ";
            sql += "LEFT OUTER JOIN DossierDoc AS SDoc ON DossierNote.ID=SDoc.DossierNoteID ";
            sql += "LEFT OUTER JOIN DossierDoc AS ADoc ON DossierNote.DossierDocID=ADoc.ID ";
            sql += "WHERE DossierNote.Status='PENDING' AND (DossierNote.DateAdded > '2015-01-01 00:00:00.000' OR DossierNote.DateModified > '2015-01-01 00:00:00.000') ";
            sql += "AND (DossierNote.ID IN (SELECT DossierNoteID FROM DossierDoc INNER JOIN Dossier ON Dossier.ID=DossierDoc.DossierID WHERE DocType='NOTE' AND DossierNoteID IS NOT NULL AND Dossier.MarkDeleted=0) ";
            sql += "OR DossierNote.DossierDocID IN (SELECT DossierDoc.ID FROM DossierDoc INNER JOIN Dossier ON Dossier.ID=DossierDoc.DossierID WHERE Dossier.MarkDeleted=0)) ";
            sql += "AND (SDoc.DossierID Is Not Null OR ADoc.DossierID Is Not Null)";
            
            using (var db = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                return db.ExecuteDataSet(sql);
            }
        }

        /// <summary>
        /// Determines whether [is document exist] [with specified uu identifier].
        /// </summary>
        /// <param name="uuId">The uu identifier.</param>
        /// <returns>Returns true if exists; otherwise false</returns>
        private bool IsDocumentExist(string uuId)
        {
            var queryBuilder = new QueryBuilder(new SolrFieldQuery("URL", string.Format(Configuration.ApplicationSetting.DossierNoteUrlFormat, uuId)))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { "ID" }
            };
            var result = _solrSearcher.Search(new SolrConfiguration(Configuration.ApplicationSetting.SolrInstanceUsedForDossierNoteStorage, 1000 * 120), queryBuilder);
            return result != null && result.NumberFound > 0;
        }

        #endregion
    }
}
