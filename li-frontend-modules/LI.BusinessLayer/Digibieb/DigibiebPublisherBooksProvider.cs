using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Search.Library.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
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
    /// Digibieb publisher books provider class
    /// </summary>
    public class DigibiebPublisherBooksProvider : BusinessBase, IDigibiebPublisherBooksProvider
    {
        #region Member variables

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The digibieb excel generator
        /// </summary>
        private readonly IDigibiebExcelGenerator _digibiebExcelGenerator;

        /// <summary>
        /// The library book title searcher
        /// </summary>
        private readonly ILibraryBookTitleSearcher _libraryBookTitleSearcher;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The company ids
        /// </summary>
        private ICollection<int> _companyIds;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="digibiebExcelGenerator">The digibieb excel generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="libraryBookTitleSearcher">The library book title searcher.</param>
        public DigibiebPublisherBooksProvider(string subSiteCode, IDigibiebUnitOfWork digibiebUnitOfWork, IDigibiebExcelGenerator digibiebExcelGenerator, IMailManager mailManager, ILibraryBookTitleSearcher libraryBookTitleSearcher)
        {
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
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the books
        /// </returns>
        public DigibiebPublisherBooksProviderResponse GetBooks(DigibiebPublisherBooksProviderRequest request)
        {
            var response = new DigibiebPublisherBooksProviderResponse();
            if (request == null || request.CompanyAdminId <= 0) return response;
            _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var publisher = _digibiebUnitOfWork.PublisherRepository.GetPublisherByUserId(request.CompanyAdminId);
            if (publisher != null && !string.IsNullOrWhiteSpace(publisher.Name))
            {
                if (request.IsCompanySelected)
                {
                    if (request.CompanyId.HasValue && request.CompanyId.Value > 0)
                    {
                        GenerateBookItems(request, response, publisher.Name);
                    }
                }
                else
                {
                    if (request.IsSearchTriggered)
                    {
                        GenerateBookItemsBySearchText(request, response, publisher.Name);
                    }
                    else
                    {
                        var navigationStatistic = _digibiebUnitOfWork.BookPurchaseRepository.GetBookPurchasedStatistic(publisher.Name, null);
                        var digibiebNavigationGroup = GenerateNavigationGroups(navigationStatistic);
                        if (digibiebNavigationGroup.HasItem())
                        {
                            response.NavigationGroups.AddRange(digibiebNavigationGroup);
                        }
                    }
                }
                response.CompanyName = publisher.Name;
            }
            return response;
        }

        /// <summary>
        /// Exports the books data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of book data.
        /// </returns>
        public byte[] Export(DigibiebPublisherBooksProviderRequest request)
        {
            byte[] export = null;
            if (request != null)
            {
                request.IsExport = true;
                var response = GetBooks(request);
                if (response != null && response.Books.HasItem())
                {
                    _digibiebExcelGenerator.Reset();
                    _digibiebExcelGenerator.Header.Add("Source", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebTitle, UiCultureCode));
                    _digibiebExcelGenerator.Header.Add("Price", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPriceHeader, UiCultureCode));
                    _digibiebExcelGenerator.Header.Add("License", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebLicense, UiCultureCode));
                    _digibiebExcelGenerator.Header.Add("CompanyName", TextResourceManager.GetResource(TextResourceKeys.Customer, UiCultureCode));
                    _digibiebExcelGenerator.ExcelData.AddRange(response.Books);
                    export = _digibiebExcelGenerator.Export();
                    SendReportToUser(request.CompanyAdminId, export);
                }
            }
            return export;
        }

        /// <summary>
        /// Gets the book transaction history for publisher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns book transaction history
        /// </returns>
        public TransactionHistoryOverview GetBookTransactionHistoryForPublisher(BookTransactionHistoryRequest request)
        {
            TransactionHistoryOverview transactionHistoryOverview = new TransactionHistoryOverview();
            if (request == null) return transactionHistoryOverview;
            var companyFilter = string.Empty;
            var publisherFilter = string.Empty;
            var sourceFilter = string.Empty;
            _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var rawFilters = NavigationUtility.ParseNavigation(request.NavigationFilters);
            if (rawFilters != null && rawFilters.Count > 0)
            {
                companyFilter = GetFilterValue(rawFilters[1], DigibiebShopFilterType.Company);
                publisherFilter = GetFilterValue(rawFilters[1], DigibiebShopFilterType.Publisher);
                sourceFilter = GetFilterValue(rawFilters[1], DigibiebShopFilterType.Source);
            }
            var searchRequest = new LibraryBookTitleSearchRequest
            {
                StartOffset = request.PageNumber > 1 ? GetOffset(request.PageNumber) : 0
            };
            searchRequest.Titles.Add(sourceFilter);
            var sourceIds = _libraryBookTitleSearcher.GetLibraryBookTitleIds(searchRequest);
            if (sourceIds.HasItem())
            {
                request.SourceId = _libraryBookTitleSearcher.GetLibraryBookTitleIds(searchRequest).ElementAt(0);
            }
            transactionHistoryOverview = GetBookTransactionHistory(request, transactionHistoryOverview, companyFilter, publisherFilter, sourceFilter);
            return transactionHistoryOverview;
        }

        /// <summary>
        /// Gets the book transaction history.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="transactionHistoryOverview">The transaction history overview.</param>
        /// <param name="companyFilter">The company filter.</param>
        /// <param name="publisherFilter">The publisher filter.</param>
        /// <param name="sourceFilter">The source filter.</param>
        /// <returns>
        /// Returns Transaction history overview
        /// </returns>
        private TransactionHistoryOverview GetBookTransactionHistory(BookTransactionHistoryRequest request, TransactionHistoryOverview transactionHistoryOverview, string companyFilter, string publisherFilter, string sourceFilter)
        {
            var bookTransactionHistory = _digibiebUnitOfWork.BookPurchaseRepository.GetBookTransactionHistoryForPublisher(companyFilter, request.SourceId ?? 0, publisherFilter, GetOffset(request.PageNumber), GetRows(request.PageNumber));
            if (bookTransactionHistory.HasData())
            {
                List<DigibiebBookTransactionHistory> transactionHistory = bookTransactionHistory.Tables[0].AsEnumerable().Select(x => new DigibiebBookTransactionHistory { CompanyName = x.Field<string>("Name"), BookPrice = x.Field<decimal>("Price"), Email = x.Field<string>("Email"), AddedFrom = x.Field<string>("AddedFrom"), License = x.Field<int>("License"), PurchasedDate = x.Field<DateTime>("PurchasedDate"), CustomerName = x.Field<string>("FullName"), Reference = x.Field<string>("Reference"), CreditUsed = x.Field<decimal>("CreditUsed") }).ToList();
                transactionHistoryOverview = new TransactionHistoryOverview() { TotalCount = bookTransactionHistory.Tables[0].Rows[0].Field<int>("TotalRows") };
                transactionHistoryOverview.TransactionHistories.AddRange(transactionHistory);
                transactionHistoryOverview.Source = sourceFilter;
            }

            return transactionHistoryOverview;
        }

        /// <summary>
        /// Sends the report to user.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="response">The response.</param>
        private void SendReportToUser(int exportedBy, byte[] response)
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
                mailData.MailAttachment.Add(new Attachment(stream, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebExportReportName, UiCultureCode) + FileExtension.Excel) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Generates the navigation groups.
        /// </summary>
        /// <param name="navigationStatistic">The navigation statistic.</param>
        /// <returns>
        /// Returns navigation group 
        /// </returns>
        private ICollection<DigibiebNavigationGroup> GenerateNavigationGroups(DataSet navigationStatistic)
        {
            var digibiebNavigationGroup = new List<DigibiebNavigationGroup>();
            if (navigationStatistic == null || !navigationStatistic.HasData()) return digibiebNavigationGroup;
            var navigationGroup = new DigibiebNavigationGroup { DisplayText = TextResourceManager.GetResource(TextResourceKeys.Customer, UiCultureCode), Field = DigibiebShopFilterType.Company };
            _companyIds = navigationStatistic.Tables[0].AsEnumerable().Select(x => x.Field<int>("CompID")).ToList();
            var navigationItems = GenerateNavigationItems(navigationStatistic.Tables[0]);
            navigationGroup.NavigationItems.AddRange(navigationItems);
            digibiebNavigationGroup.Add(navigationGroup);
            return digibiebNavigationGroup;
        }

        /// <summary>
        /// Generates the navigation items.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <returns>
        /// Returns navigation items 
        /// </returns>
        private static ICollection<DigibiebNavigationItem> GenerateNavigationItems(DataTable purchasedBooks)
        {
            var digibiebNavigationItems = new List<DigibiebNavigationItem>();
            digibiebNavigationItems.AddRange(purchasedBooks.AsEnumerable().Select(x => new DigibiebNavigationItem { Value = x.Field<int>("CompID").ToString(CultureInfo.InvariantCulture), DisplayText = x.Field<string>("Name"), Count = x.Field<int>("BookCount"), NavigationType = string.Empty }));
            return digibiebNavigationItems;
        }

        /// <summary>
        /// Gets the start offset.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns>
        /// Returns Offset
        /// </returns>
        private static int GetOffset(int currentPage)
        {
            return currentPage > 0 ? ((currentPage - 1) * ConfigurationParameter.PageSizeForAdminModule) + 1 : 1;
        }

        /// <summary>
        /// Gets the rows.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns>
        /// Returns next rows
        /// </returns>
        private static int GetRows(int currentPage)
        {
            return currentPage > 0 ? currentPage * ConfigurationParameter.PageSizeForAdminModule : ConfigurationParameter.PageSizeForAdminModule;
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <param name="field">The field.</param>
        /// <returns>
        /// Returns navigation request value
        /// </returns>
        private static string GetFilterValue(ICollection<RawFilter> filters, string field)
        {
            var filterValue = string.Empty;
            var value1 = filters.Where(x => string.Equals(x.Field, field, StringComparison.OrdinalIgnoreCase) && x.Values.Count > 0).Select(s => s.Values.First());
            var enumerable = value1 as string[] ?? value1.ToArray();
            if (enumerable.Any())
            {
                filterValue = enumerable[0];
            }
            return filterValue;
        }

        /// <summary>
        /// Generates the book items by search text.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        private void GenerateBookItemsBySearchText(DigibiebPublisherBooksProviderRequest request, DigibiebPublisherBooksProviderResponse response, string publisherName)
        {
            List<int?> sourceIds = null;
            var searchText = request.NavigationFilters.Where(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase)).Select(y => y.Value).FirstOrDefault();
            request.SearchText = string.IsNullOrWhiteSpace(request.SearchText) ? searchText : request.SearchText;
            var sources = GetSourcesBySearchText(request, publisherName);
            if (sources != null)
            {
                sourceIds = sources.Select(x => x.SourceId).ToList();
                response.TotalSourceCount = sourceIds.Count;
            }
            if (sourceIds != null && sourceIds.Count > 0)
            {
                if (!request.IsExport)
                {
                    var navigationStatistic = _digibiebUnitOfWork.BookPurchaseRepository.GetBookPurchasedStatistic(publisherName, sourceIds);
                    var digibiebNavigationGroup = GenerateNavigationGroups(navigationStatistic);
                    if (digibiebNavigationGroup.HasItem())
                    {
                        response.NavigationGroups.AddRange(digibiebNavigationGroup);
                    }
                }
                if (sourceIds.Count == 1)
                {
                    var resultBooks = _digibiebUnitOfWork.BookPurchaseRepository.GetBookByCompany(sourceIds, GetOffset(request.PageNumber), GetRows(request.PageNumber), publisherName, request.IsExport, _companyIds, false);
                    if (resultBooks.HasData())
                    {
                        response.TotalCount = resultBooks.Tables[0].Rows[0].Field<int>("TotalRows");
                        response.Books.AddRange(resultBooks.Tables[0].AsEnumerable().Select(x => new DigibiebBook { BookPrice = CultureHelper.FormatNumber(UiCultureCode, x.Field<decimal>("Price")), Price = x.Field<decimal>("Price"), License = x.Field<int>("License"), CompanyName = x.Field<string>("Name"), Source = sources.FirstOrDefault(y => y.SourceId == x.Field<int?>("SourceId"))?.Source, SourceId = x.Field<int?>("SourceId") }).ToList());
                    }
                }
            }
        }

        /// <summary>
        /// Gets the sources by search text.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>Returns the collection of library books.</returns>
        private ICollection<LibraryBook> GetSourcesBySearchText(DigibiebPublisherBooksProviderRequest request, string publisher)
        {
            var searchRequest = new LibraryBookTitleSearchRequest { SearchText = request.SearchText };
            var sources = _libraryBookTitleSearcher.GetLibraryBookTitles(searchRequest, publisher);
            return sources;
        }

        /// <summary>
        /// Generates the book items.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        private void GenerateBookItems(DigibiebPublisherBooksProviderRequest request, DigibiebPublisherBooksProviderResponse response, string publisherName)
        {
            var companyIds = new List<int>();
            var isSearchFilter = request.NavigationFilters.HasItem() && request.NavigationFilters.Any(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase));
            var searchText = isSearchFilter ? request.NavigationFilters.Where(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase)).Select(y => y.Value).FirstOrDefault() : string.Empty;
            request.SearchText = string.IsNullOrWhiteSpace(request.SearchText) ? searchText : request.SearchText;
            var bookIds = _digibiebUnitOfWork.BookPurchaseRepository.GetBookIds(request.CompanyId ?? 0, publisherName);
            if (bookIds != null && bookIds.Count > 0)
            {
                if (request.CompanyId != null) companyIds.Add(request.CompanyId.Value);
                var resultBooks = _digibiebUnitOfWork.BookPurchaseRepository.GetBookByCompany(bookIds, null, null, publisherName, false, companyIds, true);
                if (resultBooks.HasData())
                {
                    var digibiebBookAddedFromStatistics = new DigibiebBookAddedFromStatistics();
                    SetBooksAddedFrom(resultBooks, digibiebBookAddedFromStatistics);
                    var searchRequest = new LibraryBookTitleSearchRequest { StartOffset = GetStartOffset(request.PageNumber), SearchText = request.SearchText };
                    searchRequest.SourceIds.AddRange(bookIds);
                    var filters = GetFilters(request.NavigationFilters, digibiebBookAddedFromStatistics);
                    var digibiebShopFilterTypes = GetDigibiebShopFilterTypes(request);
                    var solrResult = _libraryBookTitleSearcher.GetLibraryBooks(searchRequest, publisherName, filters, GetFacets(digibiebShopFilterTypes, request.IsExport, digibiebBookAddedFromStatistics), request.IsExport);
                    ParseSolrResult(solrResult, response, resultBooks, request.IsExport);
                }
            }
        }

        /// <summary>
        /// Gets the digibieb shop filter types.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the digibieb shop filter types.</returns>
        private static IEnumerable<string> GetDigibiebShopFilterTypes(DigibiebPublisherBooksProviderRequest request)
        {
            var digibiebShopFilterTypes = new List<string> { DigibiebShopFilterType.PurchasedBooks, DigibiebShopFilterType.NonBuyableBooks, DigibiebShopFilterType.AnnualPackageBooks, DigibiebShopFilterType.AllInBooks, DigibiebShopFilterType.CollectionAccess };
            return !request.NavigationFilters.HasItem() ? digibiebShopFilterTypes : digibiebShopFilterTypes.Except(request.NavigationFilters.Select(x => x.Type).ToList()).ToList();
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="navigationRequest">The navigation request.</param>
        /// <param name="digibiebBookAddedFromStatistics">The digibieb book added from statistics.</param>
        /// <returns>
        /// Returns solr query filter
        /// </returns>
        private static ICollection<ISolrQuery> GetFilters(ICollection<DigibiebNavigationRequest> navigationRequest, DigibiebBookAddedFromStatistics digibiebBookAddedFromStatistics)
        {
            var filters = new List<ISolrQuery>();
            if (navigationRequest.HasItem())
            {
                foreach (var request in navigationRequest)
                {
                    if (string.Equals(request.Type, DigibiebShopFilterType.PurchasedBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.BooksPurchasedFromShop.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.BooksPurchasedFromShop.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.NonBuyableBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.BooksPurchasedFromAccessRight.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.BooksPurchasedFromAccessRight.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.AnnualPackageBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.AnnualPackageBooksFromAccessRight.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.AnnualPackageBooksFromAccessRight.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    SetOtherFilters(request, filters, digibiebBookAddedFromStatistics);
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="applyFacet">The apply facet.</param>
        /// <param name="isExport">if set to <c>true</c> then is export.</param>
        /// <param name="digibiebBookAddedFromStatistics">The digibieb book added from statistics.</param>
        /// <returns>
        /// Returns facets
        /// </returns>
        private static ICollection<ISolrFacet> GetFacets(IEnumerable<string> applyFacet, bool isExport, DigibiebBookAddedFromStatistics digibiebBookAddedFromStatistics)
        {
            var facets = new List<ISolrFacet>();
            if (!isExport)
            {
                foreach (var facetItem in applyFacet)
                {
                    if (string.Equals(facetItem, DigibiebShopFilterType.PurchasedBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.BooksPurchasedFromShop.HasItem())
                    {
                        facets.Add(new SolrJsonFacet(DigibiebShopFilterType.PurchasedBooks, JsonFacetType.Query)
                        {
                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.BooksPurchasedFromShop.Select(x => x.ToString(CultureInfo.InvariantCulture))))
                        });
                    }
                    if (string.Equals(facetItem, DigibiebShopFilterType.NonBuyableBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.BooksPurchasedFromAccessRight.HasItem())
                    {
                        facets.Add(new SolrJsonFacet(DigibiebShopFilterType.NonBuyableBooks, JsonFacetType.Query)
                        {
                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.BooksPurchasedFromAccessRight.Select(x => x.ToString(CultureInfo.InvariantCulture))))
                        });
                    }
                    if (string.Equals(facetItem, DigibiebShopFilterType.AnnualPackageBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.AnnualPackageBooksFromAccessRight.HasItem())
                    {
                        facets.Add(new SolrJsonFacet(DigibiebShopFilterType.AnnualPackageBooks, JsonFacetType.Query)
                        {
                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.AnnualPackageBooksFromAccessRight.Select(x => x.ToString(CultureInfo.InvariantCulture))))
                        });
                    }
                    SetOtherFacets(facetItem, facets, digibiebBookAddedFromStatistics);
                }
            }
            return facets;
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="response">The response.</param>
        /// <param name="resultBooks">The result books.</param>
        /// <param name="isExport">if it is true then is export.</param>
        private void ParseSolrResult(SolrResult solrResult, DigibiebPublisherBooksProviderResponse response, DataSet resultBooks, bool isExport)
        {
            if (solrResult?.NumberFound > 0)
            {
                response.TotalCount = solrResult.NumberFound;
                if (solrResult.Documents.HasItem())
                {
                    SetBooksInformation(solrResult.Documents, response, resultBooks);
                    if (solrResult.JsonFacet != null && solrResult.JsonFacet.Facets.HasItem() && !isExport)
                    {
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.PurchasedBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.PurchasedBooks].Count.HasValue)
                        {
                            response.TotalBuyableBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.PurchasedBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.NonBuyableBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.NonBuyableBooks].Count.HasValue)
                        {
                            response.TotalNonBuyableBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.NonBuyableBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.AnnualPackageBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.AnnualPackageBooks].Count.HasValue)
                        {
                            response.TotalAnnualPackageBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.AnnualPackageBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.AllInBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.AllInBooks].Count.HasValue)
                        {
                            response.TotalAllInBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.AllInBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.CollectionAccess) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.CollectionAccess].Count.HasValue)
                        {
                            response.TotalCollectionAccessBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.CollectionAccess].Count.Value;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sets the books information.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="response">The response.</param>
        /// <param name="resultBooks">The result books.</param>
        private void SetBooksInformation(IEnumerable<SolrDocument> documents, DigibiebPublisherBooksProviderResponse response, DataSet resultBooks)
        {
            foreach (var document in documents)
            {
                var book = new DigibiebBook
                {
                    Source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault(),
                    SourceId = document.GetValue<int?>(SearchIndex.SourceId)
                };
                if (book.Source != null && book.SourceId.HasValue)
                {
                    var libraryBook = resultBooks.HasData() ? resultBooks.Tables[0].AsEnumerable().FirstOrDefault(x => book.SourceId == x.Field<int?>("SourceId")) : null;
                    if (libraryBook != null)
                    {
                        book.BookPrice = CultureHelper.FormatNumber(UiCultureCode, libraryBook.Field<decimal>("Price"));
                        book.Price = libraryBook.Field<decimal>("Price");
                        book.License = libraryBook.Field<int>("License");
                        book.CompanyName = libraryBook.Field<string>("Name");
                        book.AddedFrom = libraryBook.Field<string>("AddedFrom");
                        response.Books.Add(book);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the books added from.
        /// </summary>
        /// <param name="resultBooks">The result books.</param>
        /// <param name="digibiebBookAddedFromStatistics">The digibieb book added from statistics.</param>
        private static void SetBooksAddedFrom(DataSet resultBooks, DigibiebBookAddedFromStatistics digibiebBookAddedFromStatistics)
        {
            var books = resultBooks.Tables[0].AsEnumerable().Select(x => new DigibiebBook { AddedFrom = x.Field<string>("AddedFrom"), SourceId = x.Field<int?>("SourceId") }).ToList();
            digibiebBookAddedFromStatistics.BooksPurchasedFromAccessRight.AddRange(books.Where(x => x.AddedFrom == DigibiebAddedFromType.Access).Where(x => x.SourceId.HasValue).Select(x => x.SourceId.Value).Distinct().ToList());
            digibiebBookAddedFromStatistics.BooksPurchasedFromShop.AddRange(books.Where(x => x.AddedFrom == DigibiebAddedFromType.Shopping || x.AddedFrom == DigibiebAddedFromType.ShoppingCredit).Where(x => x.SourceId.HasValue).Select(x => x.SourceId.Value).Distinct().ToList());
            SetOtherBooksAddedFrom(digibiebBookAddedFromStatistics, books);
        }

        /// <summary>
        /// Gets the start offset.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns>Returns the start offset.</returns>
        private static int GetStartOffset(int currentPage)
        {
            return currentPage > 0 ? ((currentPage - 1) * ConfigurationParameter.PageSizeForAdminModule) : 0;
        }

        /// <summary>
        /// Sets the other filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="digibiebBookAddedFromStatistics">The digibieb book added from statistics.</param>
        private static void SetOtherFilters(DigibiebNavigationRequest request, ICollection<ISolrQuery> filters, DigibiebBookAddedFromStatistics digibiebBookAddedFromStatistics)
        {
            if (string.Equals(request.Type, DigibiebShopFilterType.AllInBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.AllInBooksFromAccessRight.HasItem())
            {
                filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.AllInBooksFromAccessRight.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()));
            }
            if (string.Equals(request.Type, DigibiebShopFilterType.CollectionAccess, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.CollectionAccess.HasItem())
            {
                filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.CollectionAccess.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()));
            }
        }

        /// <summary>
        /// Sets the other facets.
        /// </summary>
        /// <param name="facetItem">The facet item.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="digibiebBookAddedFromStatistics">The digibieb book added from statistics.</param>
        private static void SetOtherFacets(string facetItem, ICollection<ISolrFacet> facets, DigibiebBookAddedFromStatistics digibiebBookAddedFromStatistics)
        {
            if (string.Equals(facetItem, DigibiebShopFilterType.AllInBooks, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.AllInBooksFromAccessRight.HasItem())
            {
                facets.Add(new SolrJsonFacet(DigibiebShopFilterType.AllInBooks, JsonFacetType.Query)
                {
                    QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.AllInBooksFromAccessRight.Select(x => x.ToString(CultureInfo.InvariantCulture))))
                });
            }
            if (string.Equals(facetItem, DigibiebShopFilterType.CollectionAccess, StringComparison.OrdinalIgnoreCase) && digibiebBookAddedFromStatistics.CollectionAccess.HasItem())
            {
                facets.Add(new SolrJsonFacet(DigibiebShopFilterType.CollectionAccess, JsonFacetType.Query)
                {
                    QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, digibiebBookAddedFromStatistics.CollectionAccess.Select(x => x.ToString(CultureInfo.InvariantCulture))))
                });
            }
        }

        /// <summary>
        /// Sets the other books added from.
        /// </summary>
        /// <param name="digibiebBookAddedFromStatistics">The digibieb book added from statistics.</param>
        /// <param name="books">The books.</param>
        private static void SetOtherBooksAddedFrom(DigibiebBookAddedFromStatistics digibiebBookAddedFromStatistics, ICollection<DigibiebBook> books)
        {
            digibiebBookAddedFromStatistics.AnnualPackageBooksFromAccessRight.AddRange(books.Where(x => x.AddedFrom == DigibiebAddedFromType.AnnualPackage).Where(x => x.SourceId.HasValue).Select(x => x.SourceId.Value).Distinct().ToList());
            digibiebBookAddedFromStatistics.AllInBooksFromAccessRight.AddRange(books.Where(x => x.AddedFrom == DigibiebAddedFromType.AccessAllIn).Where(x => x.SourceId.HasValue).Select(x => x.SourceId.Value).Distinct().ToList());
            digibiebBookAddedFromStatistics.CollectionAccess.AddRange(books.Where(x => x.AddedFrom == DigibiebAddedFromType.CollectionAccess).Where(x => x.SourceId.HasValue).Select(x => x.SourceId.Value).Distinct().ToList());
        }

        #endregion
    }
}


