using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Digibieb access rights management class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DigibiebBookExporter : BusinessBase, IDigibiebBookExporter
    {
        #region Member variables

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The digibieb excel generator
        /// </summary>
        private readonly IDigibiebExcelGenerator _digibiebExcelGenerator;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The digibieb allotted books
        /// </summary>
        private ICollection<BookPurchaseDTO> _digibiebAllottedBooks;

        /// <summary>
        /// The text search
        /// </summary>
        private string _textSearch;

        /// <summary>
        /// The library book title searcher
        /// </summary>
        private readonly ILibraryBookTitleSearcher _libraryBookTitleSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="digibiebExcelGenerator">The digibieb excel generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="libraryBookTitleSearcher">The library book title searcher.</param>
        public DigibiebBookExporter(string subSiteCode, IDigibiebUnitOfWork digibiebUnitOfWork, ISolrSearcher solrSearcher, IDigibiebExcelGenerator digibiebExcelGenerator, IMailManager mailManager, ILibraryBookTitleSearcher libraryBookTitleSearcher)
        {
            _solrSearcher = solrSearcher;
            _digibiebUnitOfWork = digibiebUnitOfWork;
            _digibiebExcelGenerator = digibiebExcelGenerator;
            _mailManager = mailManager;
            _libraryBookTitleSearcher = libraryBookTitleSearcher;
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
            _digibiebExcelGenerator.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _libraryBookTitleSearcher.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _digibiebExcelGenerator.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _libraryBookTitleSearcher.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Exports the books data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of book data.
        /// </returns>
        public byte[] Export(DigibiebBookListRequest request)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                if (request != null)
                {
                    var response = new DigibiebBooklistResponse();
                    response = request.IsSearchTriggered ? Export(request, response) : ExportAll(request, response);
                    if (response != null && response.Books.HasItem())
                    {
                        _digibiebExcelGenerator.Reset();
                        _digibiebExcelGenerator.Header.Add("Title", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebTitle, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("Publisher", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPublisher, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("Author", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebAuthor, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("Isbn", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebIsbn, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("Price", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPriceHeader, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("License", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebLicense, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("LI", Core.Common.Constants.SubSiteCode.LegalIntelligence);
                        _digibiebExcelGenerator.Header.Add("PI", Core.Common.Constants.SubSiteCode.PublicIntelligence);
                        _digibiebExcelGenerator.Header.Add("TI", Core.Common.Constants.SubSiteCode.TaxIntelligence);
                        _digibiebExcelGenerator.Header.Add("OrderDate", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebBookTransactionHistoryDateHeader, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("CustomerName", TextResourceManager.GetResource(TextResourceKeys.User, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("CompanyName", TextResourceManager.GetResource(TextResourceKeys.CompanyName, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("Email", TextResourceManager.GetResource(TextResourceKeys.SalesReportEmailHeader, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("TransactionType", TextResourceManager.GetResource(TextResourceKeys.SalesReportTransactionTypeHeader, UiCultureCode));
                        _digibiebExcelGenerator.Header.Add("Reference", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryReference, UiCultureCode));
                        _digibiebExcelGenerator.ExcelData.AddRange(response.Books);
                        var export = _digibiebExcelGenerator.Export();
                        SendReportToUser(request.AdminUserId, export);
                        return export;
                    }
                }
                return new byte[0];
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [Export-Main]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns the books.
        /// </returns>
        private DigibiebBooklistResponse ExportAll(DigibiebBookListRequest request, DigibiebBooklistResponse response)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                if (request != null)
                {
                    _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                    if (request.CompanyId > 0)
                    {
                        var companyAccessCodes = _digibiebUnitOfWork.CompanyAccessRepository.GetLibraryBookAccessCodesByCompany(request.CompanyId);
                        var companySubSiteAccess = _digibiebUnitOfWork.CompanySiteAccessRepository.GetCompanySubSiteAccessId(request.CompanyId);
                        if (companyAccessCodes.HasItem())
                        {
                            GetAllottedBookLicense(request.CompanyId);
                            var accessCodes = companyAccessCodes.Select(x => x.AccessCode1).Distinct().ToList();
                            if (accessCodes.HasItem())
                            {
                                var filters = GetFilters(request.NavigationRequest, accessCodes);
                                var solrResult = GetSolrResults(0, accessCodes.Count, filters);
                                ParseSolrResult(companyAccessCodes, solrResult, response, companySubSiteAccess);
                            }
                        }
                    }
                }
                return response;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [ExportAll]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <returns>Returns the books.
        /// </returns>
        private DigibiebBooklistResponse Export(DigibiebBookListRequest request, DigibiebBooklistResponse response)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                if (request != null)
                {
                    var filters = GetFilters(request.NavigationRequest, null);
                    var solrResult = GetSolrResults(0, 1, filters);
                    if (solrResult?.NumberFound > 0 && solrResult.Documents.HasItem())
                    {
                        GetDistinctCompanyBookList(solrResult.Documents[0], response);
                    }
                }
                return response;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [Export]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Gets the distinct company book list.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="response">The response.</param>
        private void GetDistinctCompanyBookList(SolrDocument document, DigibiebBooklistResponse response)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var books = new List<DigibiebBook>();
                var accessCode = document.GetValue<string[]>(SearchIndex.AccessCode)[0];
                var sourceId = document.GetValue<int?>(SearchIndex.SourceId);
                var companyListItems = _digibiebUnitOfWork.CompanyAccessRepository.GetAssignLibraryBookCompanyIds(accessCode);
                if (companyListItems.HasItem())
                {
                    foreach (var item in companyListItems)
                    {
                        var companyAccessCodes = _digibiebUnitOfWork.CompanyAccessRepository.GetLibraryBookAccessCodesByCompany(item.CompID);
                        var companySubSiteAccess = _digibiebUnitOfWork.CompanySiteAccessRepository.GetCompanySubSiteAccessId(item.CompID);
                        if (companyAccessCodes.HasItem())
                        {
                            GetAllottedBookLicense(item.CompID, sourceId);
                            var subSites = companyAccessCodes.Where(x => x.AccessCodeID == item.AccessCodeID).Select(x => x.SiteId).Distinct().ToList();
                            var accessCodeItem = companyAccessCodes.FirstOrDefault(x => document.GetValue<string[]>(SearchIndex.AccessCode).Contains(x.AccessCode1));
                            var book = ConstructLibraryBook(document, accessCodeItem);
                            if (book != null)
                            {
                                if (subSites.HasItem())
                                {
                                    book.SubSites.AddRange(GetSubSiteAccess(companySubSiteAccess, subSites));
                                }
                                books.Add(book);
                            }
                        }
                    }
                    if (books.HasItem())
                    {
                        response.Books.AddRange(books.OrderBy(x => x.Source).ThenBy(x => x.Publisher).ToList());
                    }
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [GetDistinctCompanyBookList]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Books details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns allocated books  
        /// </returns>
        private void GetAllottedBookLicense(int companyId)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                _digibiebUnitOfWork.BookPurchaseRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var getBooksLicense = _digibiebUnitOfWork.BookPurchaseRepository.GetBooksLicense(companyId, null);
                if (getBooksLicense.HasData())
                {
                    _digibiebAllottedBooks = getBooksLicense.Tables[0].AsEnumerable().Select(x => new BookPurchaseDTO
                    {
                        CompanyName = x.Field<string>("CompanyName"),
                        CompanyId = x.Field<int>("CompanyId"),
                        License = x.Field<int>("License"),
                        SourceId = x.Field<int?>("SourceId"),
                        AddedFrom = x.Field<string>("AddedFrom"),
                        Reference = x.Field<string>("Reference"),
                        BookPrice = x.Field<decimal?>("Price"),
                        Email = x.Field<string>("Email"),
                        CustomerName = x.Field<string>("FullName"),
                        PurchaseOn = x.Field<DateTime?>("DateModified")
                    }).ToList();
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [GetAllottedBookLicense]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Gets the allotted book license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns allocated books  
        /// </returns>
        private void GetAllottedBookLicense(int companyId, int? sourceId)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                _digibiebUnitOfWork.BookPurchaseRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var getBooksLicense = _digibiebUnitOfWork.BookPurchaseRepository.GetBooksLicense(companyId, sourceId);
                if (getBooksLicense.HasData())
                {
                    _digibiebAllottedBooks = getBooksLicense.Tables[0].AsEnumerable().Select(x => new BookPurchaseDTO
                    {
                        CompanyName = x.Field<string>("CompanyName"),
                        CompanyId = x.Field<int>("CompanyId"),
                        License = x.Field<int>("License"),
                        SourceId = x.Field<int?>("SourceId"),
                        AddedFrom = x.Field<string>("AddedFrom"),
                        Reference = x.Field<string>("Reference"),
                        BookPrice = x.Field<decimal?>("Price"),
                        Email = x.Field<string>("Email"),
                        CustomerName = x.Field<string>("FullName"),
                        PurchaseOn = x.Field<DateTime?>("DateModified")
                    }).ToList();
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [GetAllottedBookLicense-1]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Sends the report to user.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="response">The response.</param>
        private void SendReportToUser(int exportedBy, byte[] response)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = _digibiebUnitOfWork.AppUserRepository.GetEmailByUserId(exportedBy),
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Template.DigibiebBookExport;
                using (var stream = new MemoryStream(response))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebExportReportName, UiCultureCode) + ".xlsx") { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [SendReportToUser]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Gets the books list.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="response">The response.</param>
        /// <param name="companySubSiteAccess">The company sub site access.</param>
        private void GetBooksList(IList<SolrDocument> documents, ICollection<AccessCodesDTO> companyAccessCodes, DigibiebBooklistResponse response, ICollection<int> companySubSiteAccess)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var books = new List<DigibiebBook>();
                if (companyAccessCodes.HasItem())
                {
                    foreach (var document in documents)
                    {
                        var accessCode = document.GetValue<string[]>(SearchIndex.AccessCode);
                        var companyAccess = companyAccessCodes.Where(x => accessCode.Contains(x.AccessCode1)).Select(x => x).ToList();
                        if (companyAccess.HasItem())
                        {
                            var subSites = companyAccess.Select(x => x.SiteId).Distinct().ToList();
                            var book = ConstructLibraryBook(document, companyAccess[0]);
                            if (book != null)
                            {
                                if (subSites.HasItem())
                                {
                                    book.SubSites.AddRange(GetSubSiteAccess(companySubSiteAccess, subSites));
                                }
                                books.Add(book);
                            }
                        }
                    }
                }
                if (books.HasItem())
                {
                    response.Books.AddRange(books.OrderBy(x => x.Source).ThenBy(x => x.Publisher).DistinctBy(x => x.Isbn).ToList());
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [GetBooksList]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }


        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="companySubSiteAccess">The company sub site access.</param>
        /// <param name="subSites">The sub sites.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        private ICollection<SubSiteAccess> GetSubSiteAccess(IEnumerable<int> companySubSiteAccess, ICollection<int> subSites)
        {
            var subSiteAccess = new List<SubSiteAccess>();
            foreach (var subSiteItem in companySubSiteAccess)
            {

                var subSite = new SubSiteAccess { SubSiteId = subSiteItem, HasAccess = subSites.HasItem() && subSites.Any(x => x == subSiteItem) };
                subSiteAccess.Add(subSite);
            }
            return subSiteAccess;
        }

        /// <summary>
        /// Constructs the library book.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="accessCodeItem">The access code item.</param>
        /// <returns>
        /// Return book library object
        /// </returns>
        private DigibiebBook ConstructLibraryBook(SolrDocument document, AccessCodesDTO accessCodeItem)
        {
            DigibiebBook book;
            if (accessCodeItem == null) return null;
            book = new DigibiebBook
            {
                Source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault(),
                SourceId = document.GetValue<int?>(SearchIndex.SourceId)
            };
            if (book.Source != null && book.SourceId.HasValue)
            {
                book.LockStatus = BookStatus.Open;
                book.AccessCodeId = accessCodeItem.AccessCodeID;
                book.Isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                book.Publisher = document.GetValue<string>(SearchIndex.Publisher);
                book.Title = document.GetValue<string>(SearchIndex.TitleText);
                var license = _digibiebAllottedBooks.HasItem() ? _digibiebAllottedBooks.FirstOrDefault(x => book.SourceId == x.SourceId) : null;
                if (license != null)
                {
                    book.License = license.License;
                    book.AddedFrom = license.AddedFrom;
                    book.Email = license.Email;
                    book.CustomerName = license.CustomerName;
                    book.Email = license.Email;
                    book.CompanyName = license.CompanyName;
                    book.TransactionType = GetTransactionType(license.AddedFrom, UiCultureCode);
                    if (license.PurchaseOn.HasValue)
                    {
                        book.PurchasedDate = license.PurchaseOn.Value;
                        book.OrderDate = CultureHelper.GetLongDateTime(UiCultureCode, license.PurchaseOn.Value);
                    }
                    if (license.BookPrice.HasValue)
                    {
                        book.Price = license.BookPrice.Value;
                        book.BookPrice = CultureHelper.FormatNumber(UiCultureCode, license.BookPrice.Value);
                    }
                    book.Reference = license.Reference;
                }
                var authors = document.GetValue<string[]>(SearchIndex.Authors);
                if (authors.HasItem())
                {
                    book.Author = string.Join(", ", authors);
                }
            }
            return book;
        }

        /// <summary>
        /// Gets the type of the transaction.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns></returns>
        public static string GetTransactionType(string type, string uiCultureCode)
        {
            var transactionType = "-";
            if (string.Equals(type, DigibiebAddedFromType.Shopping, StringComparison.OrdinalIgnoreCase))
            {
                transactionType = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeRegular, uiCultureCode);
            }
            else if (string.Equals(type, DigibiebAddedFromType.ShoppingCredit, StringComparison.OrdinalIgnoreCase))
            {
                transactionType = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeCredit, uiCultureCode);
            }
            else if (string.Equals(type, DigibiebAddedFromType.AccessAllIn, StringComparison.OrdinalIgnoreCase))
            {
                transactionType = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeAllIn, uiCultureCode);
            }
            return transactionType;
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="navigationRequest">The navigation request.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns solr query filter
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private ICollection<ISolrQuery> GetFilters(ICollection<DigibiebNavigationRequest> navigationRequest, ICollection<string> accessCodes)
        {
            var filters = new List<ISolrQuery>();
            if (accessCodes.HasItem())
            {
                filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes));
            }
            if (navigationRequest.HasItem())
            {
                foreach (var request in navigationRequest)
                {
                    if (string.Equals(request.Type, DigibiebShopFilterType.Publisher, StringComparison.OrdinalIgnoreCase))
                    {
                        filters.Add(new SolrFieldQuery(SearchIndex.Publisher, request.Value));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase))
                    {
                        _textSearch = request.Value;
                    }
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="rows">The rows.</param>
        /// <param name="filters">The filters.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetSolrResults(int start, int rows, ICollection<ISolrQuery> filters)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var queryConstructor = new QueryConstructor();
                var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                if (!string.IsNullOrWhiteSpace(_textSearch) && !LibraryHelper.IsIsbn(_textSearch))
                {
                    queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = _textSearch, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
                }

                var queryBuilder = new QueryBuilder(string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrQuery("_query_:\"{!lithes df=$authorField q.op=AND v=$authorQuery}\""), new SolrQuery(queryConstructor.Query) }, QueryOperator.Or))
                {
                    Start = start,
                    Rows = rows,
                    OrderBy = new[] { new SortOrder(SearchIndex.SortNumber) },
                    Fields = new[] { SearchIndex.AccessCode, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.BookPrice, SearchIndex.SourceId },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                    }
                };
                if (filters.HasItem())
                {
                    queryBuilder.FilterQueries.AddRange(filters);
                }

                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    SetExtraParams(queryBuilder, queryConstructor);
                }

                if (!string.IsNullOrWhiteSpace(solrFixedParameters))
                {
                    queryBuilder.ParseQueryString(solrFixedParameters);
                }

                if (LibraryHelper.IsIsbn(_textSearch))
                {
                    queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, _textSearch));
                }

                queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
                {
                    new SolrQuery("*")
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                return result;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [GetSolrResults]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        private void SetExtraParams(QueryBuilder queryBuilder, QueryConstructor queryConstructor)
        {
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            if (queryConstructor?.QueryParameters?.Count > 0)
            {
                queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("authorQuery", _textSearch));
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="response">The response.</param>
        /// <param name="companySubSiteAccess">The company sub site access.</param>
        private void ParseSolrResult(ICollection<AccessCodesDTO> companyAccessCodes, SolrResult solrResult, DigibiebBooklistResponse response, ICollection<int> companySubSiteAccess)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                if (solrResult?.NumberFound > 0 && solrResult.Documents.HasItem())
                {
                    GetBooksList(solrResult.Documents, companyAccessCodes, response, companySubSiteAccess);
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [ParseSolrResult]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }
        #endregion
    }
}
