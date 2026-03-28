using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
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
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// library book parser class
    /// </summary>

    public class LibraryBookParser : BusinessBase, ILibraryBookParser
    {

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// Gets or sets the books purchased from shop.
        /// </summary>
        /// <value>
        /// The books purchased from shop.
        /// </value>
        public ICollection<int?> BooksPurchasedFromShop { get; }

        /// <summary>
        /// Gets or sets the digibieb allotted books.
        /// </summary>
        /// <value>
        /// The digibieb allotted books.
        /// </value>
        public ICollection<BookPurchaseDTO> DigibiebAllottedBooks { get; }

        /// <summary>
        /// Gets or sets the is sub site check required.
        /// </summary>
        /// <value>
        /// The is sub site check required.
        /// </value>
        public bool IsSubSiteCheckRequired { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookshopProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        public LibraryBookParser(string subSiteCode, IDigibiebUnitOfWork digibiebUnitOfWork, ISolrSearcher solrSearcher, ISolrDocumentParser solrDocumentParser)
        {
            _solrSearcher = solrSearcher;
            _digibiebUnitOfWork = digibiebUnitOfWork;
            _solrDocumentParser = solrDocumentParser;
            SubSiteCode = subSiteCode;
            BooksPurchasedFromShop = new List<int?>();
            DigibiebAllottedBooks = new List<BookPurchaseDTO>();
        }

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _solrDocumentParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrDocumentParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses result and get the book list item.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="response">The response.</param>
        /// <param name="digibiebAccessCodes">The digibieb access codes.</param>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        public void Parse(int? companyId, SolrResult solrResult, DigibiebBookshopResponse response, ICollection<AccessCodesDTO> digibiebAccessCodes, ICollection<Data.Entity.AccessCode> companyAccessCodes, ICollection<Model.BusinessModel.SearchV2.Document> solrDocuments)
        {
            _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            SetDocumentParseOption();
            if (response != null)
            {
                GetBooksList(companyId ?? 0, solrDocuments.HasItem() ? solrDocuments : GetDocuments(solrResult?.Documents), response, companyAccessCodes, digibiebAccessCodes);
                if (response.Books.HasItem())
                {
                    var isbnSolrResult = GetSolrResults(response.Books.Select(x => x.Isbn).ToList());
                    AssignCoverImageDocumentId(isbnSolrResult.Documents, response.Books);
                }
                GetCreditAmount(companyId ?? 0, response);
            }
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            BooksPurchasedFromShop.Clear();
            DigibiebAllottedBooks.Clear();
        }

        /// <summary>
        /// Gets list of purchased books by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        public void GetBooks(int companyId, int? sourceId)
        {
            _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var books = _digibiebUnitOfWork.BookPurchaseRepository.GetBookByCompany(companyId, sourceId);
            if (books.HasData())
            {
                DigibiebAllottedBooks.AddRange(books.Tables[0].AsEnumerable().Select(x => new BookPurchaseDTO { Reference = x.Field<string>("Reference"), SourceId = x.Field<int?>("SourceId"), Price = x.Field<decimal>("Price"), BookPrice = x.Field<decimal?>("Price"), License = x.Field<int>("License"), PurchaseOn = x.Field<DateTime?>("PurchasedDate"), AddedFrom = x.Field<string>("AddedFrom"), Id = x.Field<long>("Id") }).ToList());
            }
            if (DigibiebAllottedBooks != null && DigibiebAllottedBooks.HasItem())
            {
                BooksPurchasedFromShop.AddRange(DigibiebAllottedBooks.Where(x => x.AddedFrom == DigibiebAddedFromType.ShoppingCredit || x.AddedFrom == DigibiebAddedFromType.Shopping).Select(x => x.SourceId).Distinct().ToList());
            }
        }

        /// <summary>
        /// Gets the credit amount.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="response">The response.</param>
        private void GetCreditAmount(int companyId, DigibiebBookshopResponse response)
        {
            var remainingCredits = _digibiebUnitOfWork.LibraryCreditRepository.GetRemainingCreditAmount(companyId);
            if (remainingCredits.HasData())
            {
                response.LibraryCredits.AddRange(remainingCredits.Tables[0].AsEnumerable().Select(x => new LibraryCredit { Publisher = x.Field<string>("Publisher"), Amount = x.Field<decimal>("Amount") }).ToList());
            }
        }

        /// <summary>
        /// Gets the solr parse document .
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <returns></returns>
        private ICollection<Model.BusinessModel.SearchV2.Document> GetDocuments(ICollection<SolrDocument> solrDocuments)
        {
            return _solrDocumentParser.Parse(solrDocuments);
        }

        /// <summary>
        /// Sets the document parse option.
        /// </summary>
        private void SetDocumentParseOption()
        {
            _solrDocumentParser.PreventCustomTitle = true;
            _solrDocumentParser.IncludeSearchTypeInUrl = false;
            _solrDocumentParser.PreventDocumentLinks = true;
            _solrDocumentParser.PreventAlternativePublications = true;
        }

        /// <summary>
        /// Assigns the cover image document identifier.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="books">The books.</param>
        private static void AssignCoverImageDocumentId(ICollection<SolrDocument> documents, ICollection<DigibiebBook> books)
        {
            if (documents.HasItem() && books.HasItem())
            {
                foreach (var book in books)
                {
                    book.CoverImageDocumentId = documents.Where(x => x.GetValue<string>(SearchIndex.IsbnIssn) == book.Isbn).Select(x => x.GetValue<string>(SearchIndex.Id)).FirstOrDefault();
                }
            }
        }

        /// <summary>
        /// Gets the books list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="response">The response.</param>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="digibiebAccessCodes">The digibieb access codes.</param>
        private void GetBooksList(int companyId, ICollection<Model.BusinessModel.SearchV2.Document> documents, DigibiebBookshopResponse response, ICollection<Data.Entity.AccessCode> companyAccessCodes, ICollection<AccessCodesDTO> digibiebAccessCodes)
        {
            var books = new List<DigibiebBook>();
            if (documents.HasItem())
            {
                foreach (var item in documents)
                {
                    BookPurchaseDTO license = null;
                    var book = new DigibiebBook();
                    var source = item.Sources.FirstOrDefault();
                    book.SourceId = item.SourceId ?? 0;
                    Data.Entity.AccessCode assignedCode = null;
                    Data.Entity.AccessCode digibiebAccessCode = null;
                    var accessCode = item.AccessCode.FirstOrDefault(y => y.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase));
                    if (!string.IsNullOrWhiteSpace(accessCode))
                    {
                        assignedCode = companyAccessCodes?.FirstOrDefault(x => string.Equals(x.AccessCode1, accessCode, StringComparison.Ordinal));
                        digibiebAccessCode = digibiebAccessCodes?.FirstOrDefault(x => string.Equals(x.AccessCode1, accessCode, StringComparison.Ordinal));
                    }
                    if (source != null && assignedCode != null)
                    {
                        license = DigibiebAllottedBooks.HasItem() ? DigibiebAllottedBooks.FirstOrDefault(x => x.SourceId == book.SourceId) : null;
                        book.AccessCodeId = assignedCode.AccessCodeID;
                        book.Source = source;
                    }
                    CollectBookInformation(license, item, book, digibiebAccessCode, response);
                    book.IsCreditExist = !_digibiebUnitOfWork.BookContractRepository.IsExist(companyId, book.Publisher) && _digibiebUnitOfWork.LibraryCreditRepository.IsExistCreditOnOrder(companyId, book.Publisher);
                    IsEditLibraryBookPrice(companyId, book);
                    if (IsSubSiteCheckRequired)
                    {
                        book.SubSites.AddRange(GetSubSiteAccess(book.AccessCodeId, companyId));
                    }
                    books.Add(book);
                }
                if (books.HasItem())
                {
                    response.Books.AddRange(books);
                }
            }
        }

        /// <summary>
        /// Determines whether is edit library book price.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="book">The book.</param>
        private void IsEditLibraryBookPrice(int companyId, DigibiebBook book)
        {
            book.IsEditBookPrice = false;
            var publisher = _digibiebUnitOfWork.PublisherRepository.GetPublisherByCompanyId(companyId);
            if (publisher != null && !string.IsNullOrWhiteSpace(publisher.Name))
            {
                var publisherName = publisher.Name.Trim();
                if (string.Equals(publisherName, book.Publisher, StringComparison.OrdinalIgnoreCase) || (PublisherName.GetKluwerPublisherNames().ContainsWithoutCase(book.Publisher) && PublisherName.GetKluwerPublisherNames().ContainsWithoutCase(publisherName)))
                {
                    book.IsEditBookPrice = true;
                }
            }
        }

        /// <summary>
        /// Collects the book information.
        /// </summary>
        /// <param name="license">The license.</param>
        /// <param name="item">The item.</param>
        /// <param name="book">The book.</param>
        /// <param name="digibiebAccessCode">The digibieb access code.</param>
        /// <param name="response">The response.</param>
        private void CollectBookInformation(BookPurchaseDTO license, Model.BusinessModel.SearchV2.Document item, DigibiebBook book, Data.Entity.AccessCode digibiebAccessCode, DigibiebBookshopResponse response)
        {
            var price = item.BookPrice;
            if (license != null)
            {
                book.License = license.License;
                book.PurchasedDate = license.PurchasedDate;
                book.IsBookPurchased = true;
                book.Reference = license.Reference;
                book.BookId = license.Id;
            }
            book.Source = item.Sources.FirstOrDefault();
            if (price.HasValue)
            {
                book.Price = Convert.ToDecimal(price.Value, CultureInfo.InvariantCulture);
                book.BookPrice = CultureHelper.FormatNumber(UiCultureCode, book.Price);
            }
            if (digibiebAccessCode != null)
            {
                book.AccessCodeId = digibiebAccessCode.AccessCodeID;
            }
            else
            {
                response.Status = LibraryBookResponseStatus.AccessCodeNotAvailable;
            }
            
            book.Isbn = item.Isbn;
            book.Publisher = item.Publisher;
            book.IsPublisherCompanyExist = IsPublisherCompanyExist(book.Publisher);
            if (!book.IsPublisherCompanyExist && string.IsNullOrWhiteSpace(response.Status))
            {
                response.Status = LibraryBookResponseStatus.PublisherEmailNotAvailable;
            }
            var authors = item.Authors;
            if (authors.HasItem())
            {
                book.Author = string.Join(", ", authors);
            }
            book.Title = item.Title;
            book.Summary = item.Summary;
            book.DocumentId = item.Id;
        }

        /// <summary>
        /// Determines the publisher company.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// true means a publisher company has also billing address in db
        /// </returns>
        private bool IsPublisherCompanyExist(string publisher)
        {
            var publisherInfo = _digibiebUnitOfWork.KnowhowCustomerIntegrationRepository.GetPublisherInfo(publisher);
            return publisherInfo.HasData() && !string.IsNullOrWhiteSpace(publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress"));
        }


        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetSolrResults(ICollection<string> isbn)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queries = new List<ISolrQuery>
            {
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Image),
                new SolrMultipleValueFieldQuery(SearchIndex.IsbnIssn, isbn) { Operator = QueryOperator.Or }
            };
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = isbn.Count,
                Fields = new[] { SearchIndex.Id, SearchIndex.IsbnIssn },
                FilterQueries = queries
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Sub site access status
        /// </returns>
        private ICollection<SubSiteAccess> GetSubSiteAccess(int codeId, int companyId)
        {
            var subSites = new List<SubSiteAccess>();
            var companySubSiteAccess = _digibiebUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId);
            var hasSubSiteAccess = _digibiebUnitOfWork.CompanyAccessRepository.GetLibraryBookSubSiteAccess(codeId, companyId);
            foreach (var subSiteItem in companySubSiteAccess)
            {
                var subSite = new SubSiteAccess { SubSiteCode = subSiteItem.SiteCode, SubSiteId = subSiteItem.SiteID };
                subSite.HasAccess = hasSubSiteAccess.HasItem() && hasSubSiteAccess.Any(x => x == subSite.SubSiteId);
                subSites.Add(subSite);
            }
            return subSites;
        }
    }
}