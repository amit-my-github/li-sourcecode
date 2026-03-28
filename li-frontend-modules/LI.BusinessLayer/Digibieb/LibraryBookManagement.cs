using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Digibieb;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Library book management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryBookManagement" />
    public class LibraryBookManagement : BusinessBase, ILibraryBookManagement
    {

        #region Member variables

        /// <summary>
        /// The law area provider
        /// </summary>
        private readonly ILawAreaProvider _lawAreaProvider;

        /// <summary>
        /// The library book unit of work
        /// </summary>
        private readonly ILibraryBookUnitOfWork _libraryBookUnitOfWork;

        /// <summary>
        /// The library book price updater
        /// </summary>
        private readonly ILibraryBookPriceUpdater _libraryBookPriceUpdater;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="lawAreaProvider">The law area provider.</param>
        /// <param name="libraryBookUnitOfWork">The library book unit of work.</param>
        /// <param name="libraryBookPriceUpdater">The library book price updater.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="logger">The logger.</param>
        public LibraryBookManagement(string subSiteCode, ILawAreaProvider lawAreaProvider, ILibraryBookUnitOfWork libraryBookUnitOfWork, ILibraryBookPriceUpdater libraryBookPriceUpdater, ISolrSearcher solrSearcher, ILogger logger)
        {
            _lawAreaProvider = lawAreaProvider;
            _libraryBookUnitOfWork = libraryBookUnitOfWork;
            _libraryBookPriceUpdater = libraryBookPriceUpdater;
            _solrSearcher = solrSearcher;
            _logger = logger;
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
            _lawAreaProvider.SubSiteCode = subSiteCode;
            _libraryBookPriceUpdater.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _lawAreaProvider.UiCultureCode = uiCultureCode;
            _libraryBookPriceUpdater.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the library book upload essential data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Library book upload essential data
        /// </returns>
        public LibraryBookUploadEssentialData GetLibraryBookUploadEssentialData(int userId)
        {
            var libraryBookUploadEssentialData = new LibraryBookUploadEssentialData();
            if (userId > 0)
            {
                var companyId = _libraryBookUnitOfWork.AppUserRepository.GetCompanyId(userId) ?? 0;
                if (companyId > 0)
                {
                    libraryBookUploadEssentialData.LawAreas.AddRange(_lawAreaProvider.GetLawAreas());
                    var publisher = _libraryBookUnitOfWork.PublisherRepository.GetPublisherByCompanyId(companyId);
                    if (publisher != null && publisher.ID > 0)
                    {
                        libraryBookUploadEssentialData.PublisherName = !string.IsNullOrWhiteSpace(publisher.Name) ? publisher.Name.Trim() : string.Empty;
                        libraryBookUploadEssentialData.LibraryCollectionNames.AddRange(GetLibraryColletionNames(publisher.ID));
                    }
                }
            }
            return libraryBookUploadEssentialData;
        }

        /// <summary>
        /// Gets the knowhow customer integration data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Knowhow customer integration data
        /// </returns>
        public KnowhowCustomerIntegrationData GetKnowhowCustomerIntegrationData(int companyId)
        {
            KnowhowCustomerIntegrationData knowhowCustomerIntegrationData = null;
            if (companyId > 0)
            {
                var knowhowCustomerIntegrationDto = _libraryBookUnitOfWork.KnowhowCustomerIntegrationRepository.GetLibraryKnowhowDetail(companyId, KnowhowType.LILibrary);
                if (knowhowCustomerIntegrationDto != null)
                {
                    knowhowCustomerIntegrationData = new KnowhowCustomerIntegrationData
                    {
                        AccountName = knowhowCustomerIntegrationDto.AccountName,
                        AccountPassword = knowhowCustomerIntegrationDto.AccountPassword,
                        RemotePath = knowhowCustomerIntegrationDto.RemotePath.Trim()
                    };
                }
            }
            return knowhowCustomerIntegrationData;
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return library book identifier.</returns>
        public long Save(LibraryBookUploadRequest request)
        {
            long? libraryBookId = null;
            if (request != null)
            {
                libraryBookId = _libraryBookUnitOfWork.LibraryBookRepository.Save(Mapper.Map<LibraryBookUploadRequest, LibraryBook>(request));
                if (libraryBookId.HasValue && libraryBookId.Value > 0 && request.Authors.HasItem())
                {

                    var libraryBookAuthors = request.Authors.Select(x => new LibraryBookAuthor { LibraryBookId = libraryBookId.Value, AuthorName = x }).ToList();
                    _libraryBookUnitOfWork.LibraryBookAuthorRepository.Save(libraryBookAuthors);
                }
            }
            return libraryBookId ?? 0;
        }

        /// <summary>
        /// Updates the book upload status.
        /// </summary>
        /// <param name="libraryBookId">The library book identifier.</param>
        public void UpdateBookUploadStatus(long libraryBookId)
        {
            if (libraryBookId > 0)
            {
                _libraryBookUnitOfWork.LibraryBookRepository.UpdateBookUploadStatus(libraryBookId);
            }
        }

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return publisher name.</returns>
        public string GetPublisherName(int companyId)
        {
            var publisherName = string.Empty;
            if (companyId > 0)
            {
                var publisher = _libraryBookUnitOfWork.PublisherRepository.GetPublisherByCompanyId(companyId);
                if (publisher != null && !string.IsNullOrWhiteSpace(publisher.Name))
                {
                    publisherName = publisher.Name.Trim();
                }
            }
            return publisherName;
        }

        /// <summary>
        /// Updates the library book price.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string UpdateLibraryBookPrice(LibraryBookPriceRequest request)
        {
            var status = string.Empty;
            if (request != null)
            {
                var result = GetPublisherByDocumentId(request.DocumentId);
                if (result != null && result.NumberFound > 0)
                {
                    var source = result.Documents.FirstOrDefault().GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                    var documentPublisher = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Publisher);
                    var oldPrice = result.Documents.FirstOrDefault().GetValue<float?>(SearchIndex.BookPrice);
                    var companyPublisherName = GetPublisherName(request.CompanyId);
                    if (string.Equals(companyPublisherName, documentPublisher, StringComparison.OrdinalIgnoreCase) || (PublisherName.GetKluwerPublisherNames().ContainsWithoutCase(documentPublisher.Trim()) && PublisherName.GetKluwerPublisherNames().ContainsWithoutCase(companyPublisherName.Trim())))
                    {
                        var price = request.Price.ToString(CultureInfo.InvariantCulture);
                        status = _libraryBookPriceUpdater.UpdatePrice(request.DocumentId, documentPublisher, price, request.PublishingStatus);
                        if (!string.Equals(status, ResponseStatus.Failure, StringComparison.OrdinalIgnoreCase))
                        {
                            LogUpdatedLibraryBookPrice(request, documentPublisher, oldPrice, source);
                        }
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the publisher by document identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// returns solr result
        /// </returns>
        private SolrResult GetPublisherByDocumentId(string documentId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, documentId))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Publisher, SearchIndex.BookPrice, SearchIndex.Source },
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Logs the updated library book price.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="oldPrice">The old price.</param>
        /// <param name="source">The source.</param>
        private void LogUpdatedLibraryBookPrice(LibraryBookPriceRequest request, string publisher, float? oldPrice, string source)
        {
            var bookOldPrice = oldPrice.HasValue ? Convert.ToDecimal(oldPrice.Value, CultureInfo.InvariantCulture) : 0;
            var appUsageLog = new ApplicationUsageLog
            {
                EventId = EventType.UpdateLibraryBookPrice,
                DocumentId = request.DocumentId,
                Publisher = publisher,
                Remarks = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "Old price: " + bookOldPrice.ToString(CultureInfo.InvariantCulture), ", New price: " + request.Price.ToString(CultureInfo.InvariantCulture), ", Publishing status: " + request.PublishingStatus),
                Timestamp = DateTime.Now,
                DocumentSource = source,
                LanguageCode = UiCultureCode,
                UserId = request.UserId
            };
            _logger.LogApplicationUsage(appUsageLog);
        }

        /// <summary>
        /// Gets the library colletion names.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns library colletion names
        /// </returns>
        private ICollection<string> GetLibraryColletionNames(int publisherId)
        {
            var libraryColletionNames = new List<string>();
            if (publisherId > 0)
            {
                var collectionNames = _libraryBookUnitOfWork.PublicationTitlesRepository.GetLibraryCollectionPublicationTitles(publisherId);
                if (collectionNames.HasItem())
                {
                    foreach (var collectionName in collectionNames)
                    {
                        var trimmedName = collectionName.TrimStart(PublicationTitleName.LibraryCollectionNamePrefix);
                        if (!string.IsNullOrWhiteSpace(trimmedName))
                        {
                            libraryColletionNames.Add(trimmedName);
                        }
                    }
                }
            }
            return libraryColletionNames;
        }

        #endregion

    }
}
