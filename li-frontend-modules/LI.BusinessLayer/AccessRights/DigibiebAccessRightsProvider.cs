using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessRights;
using LI.Model.BusinessModel.AccessRights;
using LI.SolrClient;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.AccessRights
{

    /// <summary>
    /// Digibieb access rights management class
    /// </summary>
    public class DigibiebAccessRightsProvider : BusinessBase, IDigibiebAccessRightsProvider
    {
        #region Member variables

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The internal knowhow access code provider
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CompanyAccessRightsProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public DigibiebAccessRightsProvider(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, ISolrSearcher solrSearcher)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns all publishers
        /// </returns>
        public ICollection<AccessRightPublisher> GetPublishers(int companyId)
        {
            var digibiebPublishers = new List<AccessRightPublisher>();
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var digibiebAccessCodes = _accessRightUnitOfWork.AccessCodeRepository.GetDigibiebAccessCodes();
            if (digibiebAccessCodes.HasItem())
            {
                var assignedAccessCode = new List<string>();
                var companyDigibiebAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetDigibiebAccessCodesByCompany(companyId);
                if (companyDigibiebAccessCodes.HasData())
                {
                    assignedAccessCode = companyDigibiebAccessCodes.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")).Distinct().ToList();
                }
                var subSiteCount = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessCount(companyId);
                digibiebPublishers.AddRange(GetDigibiebPublishers(digibiebAccessCodes.Select(x => x.AccessCode1).Distinct().ToList(), subSiteCount, assignedAccessCode));
                if (digibiebPublishers.HasItem())
                {
                    var bookContracts = GetBookContracts(companyId);
                    if (bookContracts.HasItem())
                    {
                        foreach (var publisher in digibiebPublishers)
                        {
                            var bookContract = bookContracts.FirstOrDefault(x => string.Equals(x.Publisher, publisher.Name, StringComparison.OrdinalIgnoreCase));
                            if (bookContract != null)
                            {
                                publisher.BookContract = Mapper.Map<LI.Data.Entity.BookContract, BookContract>(bookContract);
                            }
                        }
                    }
                }
            }
            return digibiebPublishers;
        }

        /// <summary>
        /// Gets the digibieb access codes by publisher.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code binding information of publisher based on publisher name
        /// </returns>
        public ICollection<Model.BusinessModel.AccessRights.AccessCode> GetAccessCodesByPublisher(string name, int companyId, string searchText)
        {
            var assignedAccessCode = new List<string>();
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var digibiebAccessCodes = _accessRightUnitOfWork.AccessCodeRepository.GetDigibiebAccessCodes();
            if (digibiebAccessCodes.HasItem())
            {
                assignedAccessCode = digibiebAccessCodes.Select(x => x.AccessCode1).Distinct().ToList();
            }
            var digibiebDocuments = GetDigibiebAccessDocuments(name, searchText, assignedAccessCode);
            var companyDigibiebAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetDigibiebAccessCodesByCompany(companyId);
            var companySubSiteAccess = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId);
            var bookLicenses = _accessRightUnitOfWork.BookLicenseRepository.GetBookLicenseByCompany(companyId);
            return ConvertToAccessModel(digibiebDocuments, digibiebAccessCodes, companyDigibiebAccessCodes, companySubSiteAccess, bookLicenses, companyId);
        }

        /// <summary>
        /// Gets the publisher by ISBN.
        /// </summary>
        /// <param name="isbnNumber">The ISBN.</param>
        /// <returns>
        /// Returns publisher name
        /// </returns>
        public string GetPublisherByIsbn(string isbnNumber)
        {
            if(!string.IsNullOrWhiteSpace(isbnNumber))
            {
                var uniqueAccessCodes = new List<string>();
                _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                var digibiebAccessCodes = _accessRightUnitOfWork.AccessCodeRepository.GetDigibiebAccessCodes();
                if (digibiebAccessCodes.HasItem())
                {
                    uniqueAccessCodes = digibiebAccessCodes.Select(x => x.AccessCode1).Distinct().ToList();
                }
                var digibiebDocument = GetPublisher(isbnNumber, uniqueAccessCodes);
                return digibiebDocument.GetValue<string>(SearchIndex.Publisher);
            }
            return null;
        }

        /// <summary>
        /// Gets the digibieb access assigned documents from solr.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="digibiebAccessCodes">The digibieb access codes.</param>
        /// <returns>
        /// Returns digibieb access assigned documents
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        private IList<SolrClient.Results.SolrDocument> GetDigibiebAccessDocuments(string publisher, string searchText, ICollection<string> digibiebAccessCodes)
        {
            var solrConfiguration = new SolrClient.Configuration.SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var filter = GetFilter(publisher, searchText);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = digibiebAccessCodes.HasItem() ? digibiebAccessCodes.Count : 0,
                OrderBy = new[] { new SortOrder(SearchIndex.SortNumber) },
                Fields = new[] { SearchIndex.AccessCode, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.BookPrice, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, digibiebAccessCodes) {Operator = QueryOperator.Or},
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            if (filter.HasItem())
            {
                queryBuilder.FilterQueries.AddRange(filter);
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.Documents;
        }

        /// <summary>
        /// Gets the digibieb documents.
        /// </summary>
        /// <param name="isbnNumber">The ISBN.</param>
        /// <param name="digibiebAccessCodes">The digibieb access codes.</param>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private SolrClient.Results.SolrDocument GetPublisher(string isbnNumber, ICollection<string> digibiebAccessCodes)
        {
            var solrConfiguration = new SolrClient.Configuration.SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Publisher },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, digibiebAccessCodes) {Operator = QueryOperator.Or},
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrFieldQuery(SearchIndex.IsbnIssn, isbnNumber)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.Documents?.FirstOrDefault();
        }

        /// <summary>
        /// Converts to digibieb access model.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="companyDigibiebAccessCodes">The company digibieb access codes.</param>
        /// <param name="companySubSiteAccess">The company sub site access.</param>
        /// <param name="bookLicense">The book license.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns digibieb access codes
        /// </returns>
        private List<Model.BusinessModel.AccessRights.AccessCode> ConvertToAccessModel(IList<SolrClient.Results.SolrDocument> documents, ICollection<AccessCodesDTO> accessCodes, DataSet companyDigibiebAccessCodes, DataSet companySubSiteAccess, ICollection<BookLicenseDTO> bookLicense, int companyId)
        {
            var digibiebAccessCodes = new List<Model.BusinessModel.AccessRights.AccessCode>();
            if (documents.HasItem())
            {
                var bookPurchaseInformation = _accessRightUnitOfWork.BookPurchaseRepository.GetBookPurchaseInformationByCompany(companyId);
                foreach (var item in documents)
                {
                    var digibiebAccessCode = new Model.BusinessModel.AccessRights.AccessCode();
                    var access = item.GetValue<string[]>(SearchIndex.AccessCode);
                    var accessItem = accessCodes.FirstOrDefault(x => x.AccessCode1 == access.First(y => y.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase)));
                    if (accessItem != null)
                    {
                        var companyDigibiebAccessCodeList = companyDigibiebAccessCodes.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == accessItem.AccessCodeID);
                        digibiebAccessCode.Id = accessItem.AccessCodeID;
                        digibiebAccessCode.Code = accessItem.AccessCode1;
                        digibiebAccessCode.Sources = GetSources(item, bookLicense);
                        if (companyDigibiebAccessCodes.HasData())
                        {
                            digibiebAccessCode.HasAccess = companyDigibiebAccessCodeList.Any(x => !x.Field<bool>("IsExcluded"));
                        }
                        if (companyDigibiebAccessCodes.HasData())
                        {
                            digibiebAccessCode.IsExcluded = companyDigibiebAccessCodeList.Any(x => x.Field<bool>("IsExcluded"));
                        }
                        if (companySubSiteAccess.HasData())
                        {
                            digibiebAccessCode.SubSites = GetSubSiteAccess(accessItem.AccessCodeID, companyDigibiebAccessCodes, companySubSiteAccess);
                        }
                        digibiebAccessCode.AddedFrom = GetAddedFrom(bookPurchaseInformation, digibiebAccessCode.Sources.ElementAt(0).SourceId);
                        digibiebAccessCodes.Add(digibiebAccessCode);
                    }
                }
            }
            return digibiebAccessCodes;
        }

        /// <summary>
        /// Gets the added from.
        /// </summary>
        /// <param name="bookPurchaseInformation">The book purchase information.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns added from
        /// </returns>
        private static string GetAddedFrom(ICollection<BookPurchaseDTO> bookPurchaseInformation, int? sourceId)
        {
            var addedFrom = string.Empty;
            if (bookPurchaseInformation != null && bookPurchaseInformation.Count > 0)
            {
                addedFrom = bookPurchaseInformation.Where(x => x.SourceId == sourceId).OrderBy(x => x.PurchasedDate).Select(x => x.AddedFrom).FirstOrDefault();
            }
            return string.IsNullOrWhiteSpace(addedFrom) ? DigibiebAddedFromType.Access : addedFrom;
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="licenses">The licenses.</param>
        /// <returns>
        /// Returns digibieb access right source
        /// </returns>
        private ICollection<AccessRightSource> GetSources(SolrClient.Results.SolrDocument document, ICollection<BookLicenseDTO> licenses)
        {
            var sources = new List<AccessRightSource>();
            if (document != null)
            {
                var source = new AccessRightSource();
                var loopSafeSource = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                source.Name = document.GetValue<string>(SearchIndex.TitleText);
                source.SourceId = document.GetValue<int?>(SearchIndex.SourceId);
                var price = document.GetValue<float?>(SearchIndex.BookPrice);
                if (price.HasValue)
                {
                    source.Price = Convert.ToDecimal(price.Value, CultureInfo.InvariantCulture);
                    source.BookPrice = CultureHelper.FormatNumber(UiCultureCode, source.Price);
                }
                if (loopSafeSource != null)
                {
                    source.DisplayCode = document.GetValue<string[]>(SearchIndex.Source)[0];
                    if (licenses.HasItem())
                    {
                        var licenseValue = licenses.FirstOrDefault(x => x.SourceId == source.SourceId);
                        if (licenseValue != null)
                        {
                            source.License = licenseValue.License;
                            source.ExtendLicense = true;
                        }
                        source.IsActive = licenses.Any(x => x.SourceId == source.SourceId);
                    }
                    source.Isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                }
                sources.Add(source);
            }
            return sources;
        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="companyDigibiebAccessCodes">The company digibieb access codes.</param>
        /// <param name="companySubSiteAccess">The company sub site access.</param>
        /// <returns>
        /// Returns digibieb sub site access
        /// </returns>
        private static ICollection<SubSiteAccess> GetSubSiteAccess(int codeId, DataSet companyDigibiebAccessCodes, DataSet companySubSiteAccess)
        {
            var subSites = new List<SubSiteAccess>();
            var hasSubSiteAccess = companyDigibiebAccessCodes.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x).ToList();
            foreach (DataRow subSiteItem in companySubSiteAccess.Tables[0].Rows)
            {
                var subSite = new SubSiteAccess { SubSiteCode = subSiteItem.Field<string>("Code"), SubSiteId = subSiteItem.Field<int>("SiteID") };
                subSite.HasAccess = hasSubSiteAccess.HasItem() && hasSubSiteAccess.Exists(x => x.Field<int>("SiteID") == subSite.SubSiteId);
                subSite.IsExclude = hasSubSiteAccess.Exists(y => y.Field<bool>("IsExcluded")) && hasSubSiteAccess.HasItem() && hasSubSiteAccess.Exists(x => x.Field<int>("SiteID") == subSite.SubSiteId);
                subSites.Add(subSite);
            }
            return subSites;
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="subSiteCount">The sub site count.</param>
        /// <param name="assignedAccessCode">The assigned access code.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object,System.Object)")]
        private ICollection<AccessRightPublisher> GetDigibiebPublishers(IList<string> accessCodes, int subSiteCount, IList<string> assignedAccessCode)
        {
            var digibiebPublishers = new List<AccessRightPublisher>();
            var solrConfiguration = new SolrClient.Configuration.SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.Publisher)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes),
                    new SolrHasValueQuery(SearchIndex.Source),
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            var assigned = assignedAccessCode.HasItem() ? GetAssignedAccessCodePublishers(assignedAccessCode) : null;
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.Publisher))
            {
                digibiebPublishers.AddRange(result.FacetFields[SearchIndex.Publisher].OrderBy(x => x.Key).Select(item => new AccessRightPublisher { Name = item.Key, AccessCount = item.Value, SubSiteCount = subSiteCount, AccessStatus = GetAccessStatus(item.Value, item.Key, assigned) }));
            }
            return digibiebPublishers;
        }

        /// <summary>
        /// Gets the access status.
        /// </summary>
        /// <param name="accessCodeCount">The access code count.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="assignAccessRightPublishers">The assign access right publishers.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private static string GetAccessStatus(int accessCodeCount, string publisher, ICollection<AccessRightPublisher> assignAccessRightPublishers)
        {
            var status = AccessRightAccessStatus.PartialAccess;
            int mappedAccessCodeCount = 0;
            if (assignAccessRightPublishers.HasItem())
            {
                var count = assignAccessRightPublishers.FirstOrDefault(x => x.Name == publisher);
                if (count != null)
                {
                    mappedAccessCodeCount = count.AccessCount;
                }
            }
            if (mappedAccessCodeCount == 0)
            {
                status = AccessRightAccessStatus.NoAccess;
            }
            else if (accessCodeCount == mappedAccessCodeCount)
            {
                status = AccessRightAccessStatus.AllAccess;
            }            
            return status;
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <returns>
        /// Returns publishers 
        /// </returns>
        private ICollection<AccessRightPublisher> GetAssignedAccessCodePublishers(IList<string> assignedAccessCodes)
        {
            var digibiebPublishers = new List<AccessRightPublisher>();
            var solrConfiguration = new SolrClient.Configuration.SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.Publisher)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, assignedAccessCodes),
                    new SolrHasValueQuery(SearchIndex.Source),
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.Publisher))
            {
                digibiebPublishers.AddRange(result.FacetFields[SearchIndex.Publisher].OrderBy(x => x.Key).Select(item => new AccessRightPublisher { Name = item.Key, AccessCount = item.Value }));
            }
            return digibiebPublishers;
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns solr query filter
        /// </returns>
        private static ICollection<ISolrQuery> GetFilter(string name, string searchText)
        {
            var filters = new List<ISolrQuery>();
            if (!string.IsNullOrWhiteSpace(name))
            {
                filters.Add(new SolrFieldQuery(SearchIndex.Publisher, name));
            }
            if (LibraryHelper.IsIsbn(searchText))
            {
                filters.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, searchText));
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filters.Add(new SolrContainQuery(SearchIndex.Source, searchText));
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets the book contracts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the book contracts.
        /// </returns>
        private ICollection<LI.Data.Entity.BookContract> GetBookContracts(int companyId)
        {
            return _accessRightUnitOfWork.BookContractRepository.GetByCompanyId(companyId);
        }

        #endregion
    }
}