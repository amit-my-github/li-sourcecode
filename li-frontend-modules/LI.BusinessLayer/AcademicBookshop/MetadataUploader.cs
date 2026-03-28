using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Ftp;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Metadata uploader class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IMetadataUploader" />
    public class MetadataUploader : BusinessBase, IMetadataUploader
    {
        #region Member variables

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The SFTP uploader
        /// </summary>
        private readonly ISftpUploader _sftpUploader;

        /// <summary>
        /// The academic bookshop directory
        /// </summary>
        private const string AcademicBookshopDirectory = "AcademicBookshop";

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataUploader" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="sftpUploader">The SFTP uploader.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sftp")]
        public MetadataUploader(string subSiteCode, IBatchJobProvider batchJobProvider, ISolrSearcher solrSearcher, IPublisherRepository publisherRepository, IDirectoryWrapper directoryWrapper, IFileWrapper fileWrapper, ISftpUploader sftpUploader, IBatchJobManager batchJobManager)
        {
            _batchJobProvider = batchJobProvider;
            _solrSearcher = solrSearcher;
            _publisherRepository = publisherRepository;
            _directoryWrapper = directoryWrapper;
            _fileWrapper = fileWrapper;
            _sftpUploader = sftpUploader;
            _batchJobManager = batchJobManager;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _batchJobProvider.SubSiteCode = subSiteCode;
            _sftpUploader.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _sftpUploader.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Uploads academic bookshop metadata xml
        /// </summary>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string Upload()
        {
            ApplicationLogManager.Logger.Info("Academic bookshop metadata uploader service has been started.");
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.AcademicBookshopMetadataUploaderService
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (!_batchJobProvider.GetStatus(BatchJobCodes.AcademicBookshopMetadataUploaderService))
            {
                UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Inactive);
                ApplicationLogManager.Logger.Info("Academic bookshop metadata uploader service is not active.");
                return ResponseStatus.BatchJobNotActive;
            }
            var publishers = _publisherRepository.GetPublishersForAcademicBookshop();
            if (publishers.HasItem())
            {
                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0}{1}", "Total Number of publisher for academic bookshop: ", publishers.Count));
                var count = GetBookCount(publishers);
                var solrResult = GetBooks(count, publishers);
                if (solrResult?.Documents != null && solrResult.Documents.HasItem())
                {
                    var books = ParseSolrResult(solrResult.Documents);
                    if (books.HasItem())
                    {
                        var xmlContent = GenerateXml(books);
                        var filePath = SaveXml(xmlContent);
                        if (!string.IsNullOrWhiteSpace(filePath))
                        {
                            UploadFile(filePath);
                        }
                    }
                }
                else
                {
                    UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Success);
                    ApplicationLogManager.Logger.Info("No book found for academic bookshop.");
                    return ResponseStatus.NoDataFound;
                }
            }
            else
            {
                UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Success);
                ApplicationLogManager.Logger.Info("No publisher found for academic bookshop.");
                return ResponseStatus.PublisherNotFound;
            }
            UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Success);
            ApplicationLogManager.Logger.Info("Academic bookshop metadata uploader service has been completed.");
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Generates the XML.
        /// </summary>
        /// <param name="bookMetadata">The book metadata.</param>
        /// <returns>Returns the xml</returns>
        private static string GenerateXml(IEnumerable<BookMetadata> bookMetadata)
        {
            return ConvertToXml(Generate(bookMetadata));
        }

        /// <summary>
        /// Generates the specified book metadata.
        /// </summary>
        /// <param name="bookMetadata">The book metadata.</param>
        /// <returns>Returns the xml.</returns>
        private static XElement Generate(IEnumerable<BookMetadata> bookMetadata)
        {
            var booksNode = new XElement(MetadataXmlField.Books);
            foreach (var metadata in bookMetadata)
            {
                var bookNode = new XElement(MetadataXmlField.Book);
                bookNode.Add(new XElement(MetadataXmlField.Title, new XCData(metadata.Title)));
                bookNode.Add(new XElement(MetadataXmlField.IsbnIssn, new XCData(metadata.Isbn)));
                bookNode.Add(new XElement(MetadataXmlField.ExternalCode, !string.IsNullOrWhiteSpace(metadata.ExternalCode) ? new XCData(metadata.ExternalCode) : null));
                bookNode.Add(new XElement(MetadataXmlField.DateAddedToLI, metadata.DateAdded?.ToString(DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture)));
                bookNode.Add(new XElement(MetadataXmlField.PublicationDate, metadata.DatePublication?.ToString(DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture)));
                bookNode.Add(new XElement(MetadataXmlField.Summary, !string.IsNullOrWhiteSpace(metadata.Summary) ? new XCData(metadata.Summary) : null));
                bookNode.Add(new XElement(MetadataXmlField.BookPrice, metadata.BookPrice.ToString()));
                bookNode.Add(new XElement(MetadataXmlField.Publisher, new XCData(metadata.Publisher)));
                booksNode.Add(bookNode);
            }
            return booksNode;
        }

        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        private static string ConvertToXml(XElement node)
        {
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + node.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>Returns the books.</returns>
        private SolrResult GetBooks(int count, IEnumerable<string> publishers)
        {
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = count,
                Fields = new[] { SearchIndex.PrimaryTitle, SearchIndex.IsbnIssn, SearchIndex.DateAdd, SearchIndex.DatePublication, SearchIndex.SummaryText, SearchIndex.BookPrice, SearchIndex.Publisher, SearchIndex.PublicationNumber },
                FilterQueries = GetFilterQueries(publishers)
            };
            var result = SearchAcademicBooks(queryBuilder);
            return result;
        }

        /// <summary>
        /// Gets the book count.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <returns>Returns the book count.</returns>
        private int GetBookCount(IEnumerable<string> publishers)
        {
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                FilterQueries = GetFilterQueries(publishers)
            };
            var result = SearchAcademicBooks(queryBuilder);
            return result?.NumberFound ?? 0;
        }

        /// <summary>
        /// Searches the academic books.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult SearchAcademicBooks(QueryBuilder queryBuilder)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            return _solrSearcher.Search(solrConfiguration, queryBuilder);
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns filter queries
        /// </returns>
        private static ICollection<ISolrQuery> GetFilterQueries(IEnumerable<string> publishers)
        {
            return new List<ISolrQuery>
            {
                new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                new SolrRangeQuery<float?>(SearchIndex.BookPrice, BookPrice.MinimumPrice, null),
                new SolrMultipleValueFieldQuery(SearchIndex.Publisher, publishers) {Operator = QueryOperator.Or}
            };
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <returns>Returns the academic book documents.</returns>
        private static ICollection<BookMetadata> ParseSolrResult(ICollection<SolrDocument> solrDocuments)
        {
            var documents = new List<BookMetadata>();
            if (solrDocuments != null && solrDocuments.Count > 0)
            {
                foreach (var solrDocument in solrDocuments)
                {
                    var document = new BookMetadata
                    {
                        Title = solrDocument.GetValue<string>(SearchIndex.PrimaryTitle),
                        Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher),
                        Isbn = solrDocument.GetValue<string>(SearchIndex.IsbnIssn),
                        Summary = solrDocument.GetValue<string>(SearchIndex.SummaryText),
                        BookPrice = solrDocument.GetValue<float?>(SearchIndex.BookPrice)
                    };
                    document.ExternalCode = PublisherName.GetKluwerPublisherNames().Any(x => string.Equals(x, document.Publisher, StringComparison.OrdinalIgnoreCase))
                        ? solrDocument.GetValue<string>(SearchIndex.PublicationNumber)
                        : document.Publisher + document.Isbn;
                    var dateAdded = solrDocument.GetValue<DateTime?>(SearchIndex.DateAdd);
                    if (dateAdded.HasValue)
                    {
                        document.DateAdded = dateAdded.Value.ToUniversalTime();
                    }
                    var datePublication = solrDocument.GetValue<DateTime?>(SearchIndex.DatePublication);
                    if (datePublication.HasValue)
                    {
                        document.DatePublication = datePublication.Value.ToUniversalTime();
                    }
                    documents.Add(document);
                }
            }
            return documents;
        }

        /// <summary>
        /// Saves the XML.
        /// </summary>
        /// <param name="xmlContent">The XML content.</param>
        /// <returns>Returns the file path</returns>
        private string SaveXml(string xmlContent)
        {
            var filePath = string.Empty;
            var fileName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", "AcademicBookshop", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Xml);
            var baseDirectory = ApplicationConfigurationManager.GetKey(ConfigKeys.TempDirectoryBasePath, SubSiteCode, string.Empty);
            if (string.IsNullOrWhiteSpace(baseDirectory)) return filePath;
            var directoryLocation = Path.Combine(baseDirectory, AcademicBookshopDirectory);
            if (!_directoryWrapper.Exists(directoryLocation))
            {
                _directoryWrapper.CreateDirectory(directoryLocation);
            }
            filePath = Path.Combine(directoryLocation, fileName);
            _fileWrapper.WriteAllText(filePath, xmlContent, Encoding.UTF8);
            return filePath;
        }

        /// <summary>
        /// Uploads to FTP.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        private void UploadFile(string filePath)
        {
            _sftpUploader.Url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AcademicBookshopSftpUrl, SubSiteCode);
            _sftpUploader.Username = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AcademicBookshopSftpUserName, SubSiteCode);
            _sftpUploader.Password = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AcademicBookshopSftpPassword, SubSiteCode);
            _sftpUploader.Upload(filePath);
            ApplicationLogManager.Logger.Info("File is uploaded successfully. File=" + filePath);
        }

        /// <summary>
        /// Updates the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <param name="status">The status.</param>
        private void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData, string status)
        {
            batchJobRunData.Status = status;
            batchJobRunData.EndTime = DateTime.Now;
            _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
        }

        #endregion
    }
}