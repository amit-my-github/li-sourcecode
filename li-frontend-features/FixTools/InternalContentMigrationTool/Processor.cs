using InternalContentMigrationTool.Data;
using InternalContentMigrationTool.Logging;
using InternalContentMigrationTool.Support;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace InternalContentMigrationTool
{
    /// <summary>
    /// Processor class
    /// </summary>
    /// <seealso cref="InternalContentMigrationTool.IProcessor" />
    public class Processor : IProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The command line parser
        /// </summary>
        private readonly ICommandLineParser _commandLineParser;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The maximum degree of parallelism
        /// </summary>
        private const int MaxDegreeOfParallelism = 4;

        /// <summary>
        /// The ext identifier query string parameter
        /// </summary>
        private const string ExtIdQueryStringParameter = "extId";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser, ISolrSearcher solrSearcher)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
            _solrSearcher = solrSearcher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="commandLineArguments">The command line arguments.</param>
        public void Process(IEnumerable<string> commandLineArguments)
        {
            _logger.InitializeLogging();
            try
            {
                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                _logger.Info(new LogData { Message = GetRequestParameterMessage() });
                var companies = GetCompanies();
                if (companies.HasData())
                {                    
                    var internalContents = GetInternalContentCompanies(companies);
                    _logger.Info(new LogData { Message = $"Candidate companies: {string.Join(", ", internalContents.Select(x => x.CompanyId))}" });
                    _logger.Info(new LogData { Message = "Total " + internalContents.Count + " companies found for internal content migration process." });
                    var companiesProcessed = 0;
                    Parallel.ForEach(internalContents, new ParallelOptions { MaxDegreeOfParallelism = MaxDegreeOfParallelism == 0 ? -1 : MaxDegreeOfParallelism }, internalContent =>
                    {
                        _logger.Info(new LogData { Message = "Migration process has been started.", CompanyId = internalContent.CompanyId, CompanyName = internalContent.CompanyName });
                        try
                        {
                            var alreadyProcessedDocumentIds = GetMigratedInternalContentDocumentIds(internalContent.CompanyId);
                            SetInternalContentDocumentsFromSolr(internalContent, alreadyProcessedDocumentIds);
                            MigrateInternalContentDocuments(internalContent, alreadyProcessedDocumentIds);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(new LogData { Message = $"Something went wrong. Please check error message. Error Message: {ex.GetStackTrace().ToString()}", CompanyId = internalContent.CompanyId, CompanyName = internalContent.CompanyName });
                        }                        
                        companiesProcessed++;
                        _logger.Info(new LogData { Message = "Migration process has been finished.", CompanyId = internalContent.CompanyId, CompanyName = internalContent.CompanyName });
                        _logger.Info(new LogData { Message = $"Migration progress: Total {companiesProcessed} companies processed out of {internalContents.Count} companies." });
                    });
                }
                else
                {
                    _logger.Warning(new LogData { Message = "Internal content feature subscribed company doesn't exist." });
                }
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Migrates the internal content documents.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        /// <param name="migratedDocumentIds">The migrated document ids.</param>
        private void MigrateInternalContentDocuments(InternalContent internalContent, ICollection<string> migratedDocumentIds)
        {
            if(internalContent.Documents.Count > 0)
            {
                _logger.Info(new LogData { Message = "The amendment of internal content records in the database process has been started.", CompanyId = internalContent.CompanyId });
                _logger.Info(new LogData { Message = $"Total {internalContent.Documents.Count} internal content records will be processed.", CompanyId = internalContent.CompanyId });
                AddInternalContent(internalContent, migratedDocumentIds);
                UpdateInternalContent(internalContent, migratedDocumentIds);
                _logger.Info(new LogData { Message = "The amendment of internal content records in the database process has been finished.", CompanyId = internalContent.CompanyId });
            }
        }

        /// <summary>
        /// Adds the content of the internal document.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        /// <param name="migratedDocumentIds">The migrated document ids.</param>
        private void AddInternalContent(InternalContent internalContent, ICollection<string> migratedDocumentIds)
        {
            var newIntenalContentDocuments = internalContent.Documents.Where(x => !migratedDocumentIds.Contains(x.DocumentId)).Select(x => x).ToList();
            if(newIntenalContentDocuments.Count > 0)
            {
                _logger.Info(new LogData { Message = $"Total {newIntenalContentDocuments.Count} new internal documents will be added.", CompanyId = internalContent.CompanyId });
                _logger.Info(new LogData { Message = $"DocumentIds associated with insert operation: {string.Join(",", newIntenalContentDocuments.Select(x => x.DocumentId))}", CompanyId = internalContent.CompanyId });
                var sqlQuery = "INSERT INTO InternalContent ([CompanyId], [UniqueId], [DocumentId], [Title], [DocumentType], [Topic], [PublicationDate], [EnactmentDate], [Text], [DateCreated], [Version], [RelationType], [UploadedByUserId]) VALUES (@CompanyId, @UniqueId, @DocumentId, @Title, @DocumentType, @Topic, @PublicationDate, @EnactmentDate, @Text, @DateCreated, @Version, @RelationType, @UploadedByUserId)";
                using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
                {
                    foreach (var document in newIntenalContentDocuments)
                    {                        
                        try
                        {
                            objDb.AddParameter("@CompanyId", internalContent.CompanyId);
                            objDb.AddParameter("@UniqueId", document.UniqueId);
                            objDb.AddParameter("@DocumentId", document.DocumentId);
                            objDb.AddParameter("@Title", document.Title);
                            objDb.AddParameter("@Text", document.Text);
                            objDb.AddParameter("@DocumentType", document.DocumentType);
                            objDb.AddParameter("@Topic", document.Topic);
                            objDb.AddParameter("@RelationType", "NONE");
                            objDb.AddParameter("@UploadedByUserId", GetUploadedByUserId(document.DocumentId, document.UniqueId, internalContent.CompanyId, internalContent.CompanyInternalContentManagerUserId));
                            if (document.PublicationDate.HasValue)
                            {
                                objDb.AddParameter("@PublicationDate", document.PublicationDate.Value);
                            }
                            else
                            {
                                objDb.AddParameter("@PublicationDate", DBNull.Value);
                            }

                            if (document.EnactmentDate.HasValue)
                            {
                                objDb.AddParameter("@EnactmentDate", document.EnactmentDate.Value);
                            }
                            else
                            {
                                objDb.AddParameter("@EnactmentDate", DBNull.Value);
                            }
                            objDb.AddParameter("@DateCreated", document.DateCreated);
                            objDb.AddParameter("@Version", "V1");
                            objDb.ExecuteNonQuery(sqlQuery);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(new LogData { Message = $"Something went wrong while adding new Internal content. Data: {JsonConvert.SerializeObject(document)}, Error Message: {ex.Message}", CompanyId = internalContent.CompanyId });
                        }                        
                    }
                }
                _logger.Info(new LogData { Message = $"New internal documents added.", CompanyId = internalContent.CompanyId });
            }
            else
            {
                _logger.Info(new LogData { Message = $"No addition in Internal contents.", CompanyId = internalContent.CompanyId });
            }
        }

        /// <summary>
        /// Updates the content of the internal document.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        /// <param name="migratedDocumentIds">The migrated document ids.</param>
        /// <exception cref="System.NotImplementedException"></exception>
        private void UpdateInternalContent(InternalContent internalContent, ICollection<string> migratedDocumentIds)
        {
            if (CommandLineArgument.AllowUpdate)
            {
                var updateIntenalContentDocuments = internalContent.Documents.Where(x => migratedDocumentIds.Contains(x.DocumentId)).Select(x => x).ToList();
                if(updateIntenalContentDocuments.Count > 0)
                {
                    _logger.Info(new LogData { Message = $"Total {updateIntenalContentDocuments.Count} existing internal documents will be updated.", CompanyId = internalContent.CompanyId });
                    _logger.Info(new LogData { Message = $"DocumentIds associated with Update operation: {string.Join(", ", updateIntenalContentDocuments.Select(x => x.DocumentId))}", CompanyId = internalContent.CompanyId });
                    var sqlQuery = "UPDATE [InternalContent] SET [UniqueId] = @UniqueId, [Title] = @Title, [DocumentType] = @DocumentType, [Topic] = @Topic, [PublicationDate] = @PublicationDate, [EnactmentDate] = @EnactmentDate, [Text] = @Text, [DateCreated] = @DateCreated WHERE CompanyId = @CompanyId AND DocumentId = @DocumentId";
                    using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
                    {
                        foreach (var document in updateIntenalContentDocuments)
                        {
                            objDb.AddParameter("@CompanyId", internalContent.CompanyId);
                            objDb.AddParameter("@UniqueId", document.UniqueId);
                            objDb.AddParameter("@DocumentId", document.DocumentId);
                            objDb.AddParameter("@Title", document.Title);
                            objDb.AddParameter("@Text", document.Text);
                            objDb.AddParameter("@DocumentType", document.DocumentType);
                            objDb.AddParameter("@Topic", document.Topic);
                            if (document.PublicationDate.HasValue)
                            {
                                objDb.AddParameter("@PublicationDate", document.PublicationDate.Value);
                            }
                            else
                            {
                                objDb.AddParameter("@PublicationDate", DBNull.Value);
                            }

                            if (document.EnactmentDate.HasValue)
                            {
                                objDb.AddParameter("@EnactmentDate", document.EnactmentDate.Value);
                            }
                            else
                            {
                                objDb.AddParameter("@EnactmentDate", DBNull.Value);
                            }
                            objDb.AddParameter("@DateCreated", document.DateCreated);
                            objDb.ExecuteNonQuery(sqlQuery);
                        }
                    }
                    _logger.Info(new LogData { Message = $"Existing internal documents updated.", CompanyId = internalContent.CompanyId });
                }
                else
                {
                    _logger.Info(new LogData { Message = $"No updation in existing Internal contents.", CompanyId = internalContent.CompanyId });
                }
            }
        }


        /// <summary>
        /// Gets the requested parameter message.
        /// </summary>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetRequestParameterMessage()
        {
            var requestParameterMessage = new StringBuilder("Checks Parameters: ");
            requestParameterMessage.Append($"Solr cloud URL: {Configuration.ApplicationSetting.SolrCloudSearchCoreUrl}");
            requestParameterMessage.Append(string.Format(CultureInfo.InvariantCulture, ", Companies: {0}", CommandLineArgument.CompanyIds.HasItem() ? string.Join(", ", CommandLineArgument.CompanyIds.ToList()) : "Not Set"));
            requestParameterMessage.Append(string.Format(CultureInfo.InvariantCulture, ", Ignore Companies: {0}", CommandLineArgument.IgnoreCompanyIds.HasItem() ? string.Join(", ", CommandLineArgument.IgnoreCompanyIds.ToList()) : "Not Set"));
            requestParameterMessage.Append(string.Format(CultureInfo.InvariantCulture, ", Allow update existing records: {0}", CommandLineArgument.AllowUpdate ? "Yes" : "No"));
            return requestParameterMessage.ToString();
        }

        /// <summary>
        /// Gets the companies details.
        /// </summary>
        /// <returns>Return companies details</returns>
        private DataSet GetCompanies()
        {
            _logger.Info(new LogData { Message = "Collecting companies information process has been started." });
            var wherefilterQuery = GetFilterQuery();
            var sqlQuery = $"SELECT C.CompID, C.Name FROM Company C {wherefilterQuery} ORDER BY C.CompID";
            using (var db = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                return db.ExecuteDataSet(sqlQuery);
            }   
        }

        /// <summary>
        /// Gets the migrated internal content document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns migrated document identifier of company
        /// </returns>
        private ICollection<string> GetMigratedInternalContentDocumentIds(int companyId)
        {
            var documentIds = new List<string>();
            _logger.Info(new LogData { Message = "Collecting migrated documents of company.", CompanyId = companyId });
            DataSet data = null;
            var sqlQuery = "SELECT DISTINCT DocumentId FROM InternalContent WHERE CompanyId = @companyId";
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@companyId", companyId);
                data = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            if (data.HasData())
            {
                documentIds.AddRange(data.Tables[0].AsEnumerable().Where(r => !string.IsNullOrWhiteSpace(r.Field<string>("DocumentId"))).Select(r => r.Field<string>("DocumentId")).ToList());
                if(documentIds.Count > 0)
                {
                    _logger.Info(new LogData { Message = $"Existing internal content document ids: {string.Join(", ", documentIds)}", CompanyId = companyId });
                }
            }
            return documentIds;
        }

        /// <summary>
        /// Gets the filter query.
        /// </summary>
        /// <returns>Return company selection filter query</returns>
        private string GetFilterQuery()
        {
            var filters = new List<string>
            {
                "C.MarkDeleted = 'N'",
                "C.IsAllowInternalContent = 1"
            };
            if (CommandLineArgument.CompanyIds.HasItem())
            {
                filters.Add(string.Format(CultureInfo.InvariantCulture, "C.CompId IN ({0})", string.Join(",", CommandLineArgument.CompanyIds)));
            }
            if (CommandLineArgument.IgnoreCompanyIds.HasItem())
            {
                filters.Add(string.Format(CultureInfo.InvariantCulture, "NOT C.CompId IN ({0})", string.Join(",", CommandLineArgument.IgnoreCompanyIds)));
            }
            var filterQuery = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : "";
            return filterQuery;
        }

        /// <summary>
        /// Gets the internal content companies.
        /// </summary>
        /// <param name="companyDataSet">The company data set.</param>
        /// <returns>
        /// Returns Internal content subscribed companies
        /// </returns>
        private static ICollection<InternalContent> GetInternalContentCompanies(DataSet companyDataSet)
        {
            var companiesDetail = new List<InternalContent>();
            if (companyDataSet.HasData())
            {
                foreach (DataRow dataRow in companyDataSet.Tables[0].Rows)
                {
                    var companyDetail = new InternalContent
                    {
                        CompanyId = dataRow.Field<int>("CompId"),
                        CompanyName = dataRow.Field<string>("Name"),
                    };
                    companyDetail.CompanyInternalContentManagerUserId = GetInternalContentAdminUserId(companyDetail.CompanyId);
                    companiesDetail.Add(companyDetail);
                }
            }
            return companiesDetail;
        }

        /// <summary>
        /// Set the internal content documents from solr.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        /// <param name="skipDocumentIds">The skip document ids.</param>
        private void SetInternalContentDocumentsFromSolr(InternalContent internalContent, ICollection<string> skipDocumentIds)
        {
            _logger.Info(new LogData { Message = "Fetching internal content documents from solr process has been started.", CompanyId = internalContent.CompanyId });
            var solrConfiguration = new SolrConfiguration(Configuration.ApplicationSetting.SolrCloudSearchCoreUrl,
                Configuration.ApplicationSetting.SolrRequestTimeout);            
            var documentbatchSize = Configuration.ApplicationSetting.InternalContentBatchSize;            
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = documentbatchSize,
                Fields = new[] { SearchIndex.Id, SearchIndex.TitleText, SearchIndex.SourceHf, SearchIndex.Topic, SearchIndex.DateAdd, SearchIndex.Url, SearchIndex.DatePublication, SearchIndex.DateEnactment, SearchIndex.Timestamp },
                FilterQueries = new List<ISolrQuery> {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.InternalContent),
                    new SolrFieldQuery(SearchIndex.AccessCode, GetInternalContentAccessCode(internalContent.CompanyId))
                }
            };
            if(!CommandLineArgument.AllowUpdate && skipDocumentIds != null && skipDocumentIds.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Id, skipDocumentIds).Not());
            }

            var solrDocuments = new List<SolrDocument>();
            try
            {
                var totalDocuments = 0;
                var totalDocumentsFetched = 0;
                do
                {
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.Documents.HasItem())
                    {
                        if (queryBuilder.Start == 0)
                        {
                            totalDocuments = result.NumberFound;
                            _logger.Info(new LogData { Message = $"Total {totalDocuments} internal content documents exist in Solr.", CompanyId = internalContent.CompanyId });
                        }
                        queryBuilder.Start += documentbatchSize;
                        totalDocumentsFetched += result.Documents.Count;
                        solrDocuments.AddRange(result.Documents);
                        _logger.Info(new LogData { Message = $"Total {solrDocuments.Count}/{totalDocuments} internal content documents fetched from Solr.", CompanyId = internalContent.CompanyId });
                    }
                } while (totalDocumentsFetched < totalDocuments);
            }
            catch (Exception ex)
            {
                _logger.Info(new LogData { Message = $"Migration process has been skipped. There are some issues while fetching documents from solr.", CompanyId = internalContent.CompanyId });
                _logger.Error(new LogData { Message = ex.ToString(), CompanyId = internalContent.CompanyId });
            }
            finally
            {                
                ParseSolrDocuments(internalContent, solrDocuments);                
            }
            _logger.Info(new LogData { Message = "Fetching internal content documents from solr process has been finished.", CompanyId = internalContent.CompanyId });
        }

        /// <summary>
        /// Parses the solr documents.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        private void ParseSolrDocuments(InternalContent internalContent, List<SolrDocument> solrDocuments)
        {
            var internalContentList = new List<Document>();
            foreach (var solrDocument in solrDocuments)
            {
                var document = new Document
                {
                    DocumentId = solrDocument.GetValue<string>(SearchIndex.Id),
                    Title = solrDocument.GetValue<string>(SearchIndex.TitleText),
                    Text = solrDocument.GetValue<string>(SearchIndex.TitleText),                                       
                    DateCreated = solrDocument.GetValue<DateTime?>(SearchIndex.DateAdd) ?? solrDocument.GetValue<DateTime?>(SearchIndex.Timestamp) ?? DateTime.Now,
                    PublicationDate = solrDocument.GetValue<DateTime?>(SearchIndex.DatePublication)?.Date,
                    EnactmentDate = solrDocument.GetValue<DateTime?>(SearchIndex.DateEnactment)?.Date,
                    DocumentType = GetDocumentType(solrDocument),
                    Topic = GetTopic(solrDocument)
                };
                var documentUrl = solrDocument.GetValue<string>(SearchIndex.Url);
                if (!string.IsNullOrWhiteSpace(documentUrl))
                {
                    var queryStringItems = documentUrl.ParseQueryString();
                    if(queryStringItems != null && queryStringItems.AllKeys.Contains(ExtIdQueryStringParameter))
                    {
                        document.UniqueId = queryStringItems.Get(ExtIdQueryStringParameter) ?? Guid.NewGuid().ToString();
                    }                    
                }
                if (!string.IsNullOrWhiteSpace(document.DocumentId) && !string.IsNullOrWhiteSpace(document.Title) && document.DateCreated != DateTime.MinValue)
                {
                    internalContentList.Add(document);
                }
                else
                {
                    _logger.Warning(new LogData { Message = $"Invalid document metadata of solr document id {document.DocumentId}.", CompanyId = internalContent.CompanyId });
                }
            }
            if (internalContentList.Count > 0)
            {                
                internalContent.Documents.AddRange(internalContentList);
            }
            _logger.Info(new LogData { Message = $"Total {internalContentList.Count} internal content documents found from solr to migrate.", CompanyId = internalContent.CompanyId });
        }

        /// <summary>
        /// Gets the internal content access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetInternalContentAccessCode(int companyId)
        {
            return Regex.Replace(Configuration.ApplicationSetting.InternalContentAccessCode, "@COMPID@", companyId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Gets the type of the document.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>Return internal content document type</returns>
        private static string GetDocumentType(SolrDocument document)
        {
            var documentType = string.Empty;
            var sourceHf = document.GetValue<string[]>(SearchIndex.SourceHf);
            if (sourceHf != null && sourceHf.Length > 0)
            {
                var parsedData = ParseFilterValue(sourceHf.Last());
                if (!string.IsNullOrEmpty(parsedData))
                {
                    documentType = parsedData;
                }
            }
            return documentType;
        }

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>
        /// Returns internal content document topic
        /// </returns>
        private static string GetTopic(SolrDocument document)
        {
            var topic = string.Empty;
            var subtype = document.GetValue<string[]>(SearchIndex.Topic);
            if (subtype != null && subtype.Length > 0)
            {
                topic = subtype[0];
            }
            return topic;
        }

        /// <summary>
        /// Parses the filter value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Filter item
        /// </returns>
        private static string ParseFilterValue(string value)
        {
            var documentType = string.Empty;
            const string separator = "_";
            if (!string.IsNullOrWhiteSpace(value))
            {
                var filterData = value.Split('|').ToArray();
                if (filterData.Length > 1)
                {
                    var index = string.Equals(filterData[filterData.Length - 1], "*", StringComparison.Ordinal) ? (filterData.Length - 2) : (filterData.Length - 1);
                    var data = filterData[index].Split(new[] { separator }, StringSplitOptions.None).ToArray();
                    if (data.Length > 1)
                    {
                        documentType = data[1];                        
                    }
                }
            }
            return documentType;
        }

        /// <summary>
        /// Gets the uploaded by user identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="internalContentManagerId">The internal content manager identifier.</param>
        /// <returns>
        /// Returns Internal content user
        /// </returns>
        private int? GetUploadedByUserId(string documentId, string uniqueId, int companyId, int? internalContentManagerId)
        {
            int? userId = null;
            if(!string.IsNullOrWhiteSpace(documentId) && !string.IsNullOrWhiteSpace(uniqueId))
            {
                var sqlQuery = "SELECT TOP 1 UB.UserID FROM UploadBatch UB INNER JOIN UploadedDocument UD ON UD.UploadBatchID = UB.ID WHERE UB.CompID = @companyId AND UD.DocumentID IN(@documentId, @uniqueId) AND UD.Action IN ('Upload', 'Update')";
                using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
                {
                    objDb.AddParameter("@companyId", companyId);
                    objDb.AddParameter("@documentId", documentId);
                    objDb.AddParameter("@uniqueId", uniqueId);
                    userId = Convert.ToInt32(objDb.ExecuteScalar(sqlQuery.ToString()));
                }
                if(userId == 0 && internalContentManagerId.HasValue)
                {
                    userId = internalContentManagerId.Value;
                }
            }
            return userId;
        }

        /// <summary>
        /// Gets the internal content administrator user identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns internal content administrator user identifier
        /// </returns>
        private static int? GetInternalContentAdminUserId(int companyId)
        {
            int? internalContentAdminUserId = null;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT TOP 1 AppUser.UserID ");
            sqlQuery.Append("FROM AppUser INNER JOIN AppUserRole ON AppUserRole.UserID = AppUser.UserID ");
            sqlQuery.Append("INNER JOIN Company ON Company.CompID = AppUser.CompID ");
            sqlQuery.Append("WHERE Company.CompID = @CompanyId AND AppUserRole.Authority = '" + UserRole.InternalContentAdministrator + "' AND Company.MarkDeleted = '" + DeleteStatus.No + "' AND AppUser.MarkDeleted = '" + DeleteStatus.No + "' ");
            using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                internalContentAdminUserId = Convert.ToInt32(objDb.ExecuteScalar(sqlQuery.ToString()));
            }
            return internalContentAdminUserId;
        }

        #endregion

    }
}
