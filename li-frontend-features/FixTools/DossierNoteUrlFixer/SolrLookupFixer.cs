using DossierNoteUrlFixer.Logging;
using LI.DataAccess;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;

namespace DossierNoteUrlFixer
{
    /// <summary>
    /// Solr lookup fixer class
    /// </summary>
    public class SolrLookupFixer : ILookupFixer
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
        /// Initializes a new instance of the <see cref="SolrLookupFixer" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="crabManager">The crab manager.</param>
        public SolrLookupFixer(ILogger logger, ISolrSearcher solrSearcher, ICrabManager crabManager)
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
            _crabManager = crabManager;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Fix by solr lookup.
        /// </summary>
        /// <param name="processedNoteIds">The processed note ids.</param>
        public void Run(List<long> processedNoteIds)
        {
            var documents = GetAffectedDocuments();
            if (documents != null && documents.Count > 0)
            {
                _logger.Info(new LogData {Message = string.Format("Total {0} effected solr document(s) found.", documents.Count)});
                var batchRecords = new List<DossierNoteBatchRecord>();
                foreach (var solrDocument in documents)
                {
                    var documentId = solrDocument.GetValue<string>("ID");
                    var batchRecord = GetDossierNote(documentId, "UPDATE");
                    if (batchRecord != null)
                    {
                        if (!processedNoteIds.Contains(batchRecord.DossierNoteId))
                        {
                            batchRecords.Add(batchRecord);
                            processedNoteIds.Add(batchRecord.DossierNoteId);
                        }
                        else
                        {
                            _logger.Info(new LogData { Message = string.Format("DocumentId={0} is already processed.", documentId) });
                        }
                    }
                    else
                    {
                        _logger.Warning(new LogData {Message = string.Format("DocumentId={0} is not found in database. Document can be deleted from solr.", documentId)});
                    }
                }
                if (batchRecords.Count >0)
                {
                    _crabManager.Update(batchRecords);
                }
            }
            else
            {
                _logger.Info(new LogData {Message = "No affected document found from solr."});
            }
        }

        /// <summary>
        /// Gets the affected documents.
        /// </summary>
        /// <returns>
        /// Returns affected documents
        /// </returns>
        private List<SolrDocument> GetAffectedDocuments()
        {
            var documents = new List<SolrDocument>();
            var start = 0;
            var totalDocument = 0;
            var fechedDocument = 0;
            const int rows = 100;
            do
            {
                var queryBuilder = new QueryBuilder(new SolrFieldQuery("URL", string.Format(Configuration.ApplicationSetting.DossierNoteUrlFormat, string.Empty)))
                {
                    Start = start,
                    Rows = rows,
                    Fields = new[] { "ID" }
                };
                var result = _solrSearcher.Search(new SolrConfiguration(Configuration.ApplicationSetting.SolrInstanceUsedForDossierNoteStorage, 1000 * 120), queryBuilder);
                if (result != null && result.Documents != null && result.Documents.Count > 0)
                {
                    documents.AddRange(result.Documents);
                    if (start == 0)
                    {
                        totalDocument = result.NumberFound;
                    }
                    fechedDocument += result.Documents.Count;
                    start += rows;
                }
                else
                {
                    break;
                }
            } while (totalDocument > fechedDocument);
            return documents;
        }


        /// <summary>
        /// Gets the dossier note.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="actionType">Type of the action.</param>
        /// <returns>
        /// Returns Dossier note batch record
        /// </returns>
        private DossierNoteBatchRecord GetDossierNote(string documentId, string actionType)
        {
            DossierNoteBatchRecord record = null;
            var sql = "SELECT DossierNote.*, AppUser.Email, AppUser.CompID, Company.Name AS CompanyName, ISNULL(SDoc.DossierID, ADoc.DossierID) AS DossierId FROM DossierNote ";
            sql += "INNER JOIN AppUser ON AppUser.UserID=DossierNote.UserID ";
            sql += "INNER JOIN Company ON AppUser.CompID=Company.CompID ";
            sql += "LEFT OUTER JOIN DossierDoc AS SDoc ON DossierNote.ID=SDoc.DossierNoteID ";
            sql += "LEFT OUTER JOIN DossierDoc AS ADoc ON DossierNote.DossierDocID=ADoc.ID ";
            sql += "WHERE DossierNote.DocumentId=@DocumentId  AND (SDoc.DossierID Is Not Null OR ADoc.DossierID Is Not Null)";

            DataSet dsData;
            using (var db = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                db.AddParameter("@DocumentId", documentId);
                dsData = db.ExecuteDataSet(sql);
            }
            if (dsData != null && dsData.Tables.Count > 0 && dsData.Tables[0].Rows.Count > 0)
            {
                var data = dsData.Tables[0].Rows[0];
                record = new DossierNoteBatchRecord
                    {
                        DossierNoteId = Convert.ToInt64(data["ID"]),
                        ActionType = actionType,
                        CompanyId = Convert.ToInt32(data["CompID"]),
                        CompanyName = data["CompanyName"].ToString(),
                        UserId = Convert.ToInt32(data["UserId"]),
                        UserEmail = data["Email"].ToString(),
                        DossierId = Convert.ToInt64(data["DossierId"]),
                        AccessCode = CommonFunctions.GetAccessCode(Convert.ToInt64(data["DossierId"]), Convert.ToInt32(data["UserId"]), Convert.ToBoolean(data["IsPublic"])),
                        Url = CommonFunctions.GetUrl(data["UuId"].ToString()),
                        DocumentId = documentId,
                        Title = data["Title"].ToString().Trim(),
                        Text = CommonFunctions.RemoveHtml(data["Text"].ToString().Trim())
                    };
            }
            return record;
        }

        #endregion

    }
}
