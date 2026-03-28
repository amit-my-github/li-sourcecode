using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using BookLicense = LI.Model.BusinessModel.AccessRights.BookLicense;

namespace LI.BusinessLayer.AccessRights
{

    /// <summary>
    /// Library Book Collection Access Manager Class
    /// </summary>
    public class LibraryBookCollectionAccessManager : BusinessBase, ILibraryBookCollectionAccessManager
    {
        #region Member variables

        /// <summary>
        /// The internal knowhow access code provider
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The library access rights manager
        /// </summary>
        private readonly ILibraryAccessRightsManager _libraryAccessRightsManager;

        /// <summary>
        /// The library book collection access unit of work
        /// </summary>
        private readonly ILibraryBookCollectionAccessUnitOfWork _libraryBookCollectionAccessUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookCollectionAccessManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="libraryAccessRightsManager">The library access rights manager.</param>
        /// <param name="libraryBookCollectionAccessUnitOfWork">The library book collection access unit of work.</param>
        public LibraryBookCollectionAccessManager(string subSiteCode, ISolrSearcher solrSearcher, ILibraryAccessRightsManager libraryAccessRightsManager, ILibraryBookCollectionAccessUnitOfWork libraryBookCollectionAccessUnitOfWork)
        {
            _solrSearcher = solrSearcher;
            _libraryAccessRightsManager = libraryAccessRightsManager;
            _libraryBookCollectionAccessUnitOfWork = libraryBookCollectionAccessUnitOfWork;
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
            _libraryAccessRightsManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryAccessRightsManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the library book collection access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveLibraryBookCollectionAccess(LibraryBookCollectionAccessSaveRequest requestData)
        {
            if (requestData != null && requestData.CompanyId > 0)
            {
                var subSiteAccess = _libraryBookCollectionAccessUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(requestData.CompanyId);
                if (subSiteAccess.Count > 0)
                {
                    var constructCompanyAccessSaveRequest = new SaveCompanyAccessRightRequest
                    {
                        CompanyId = requestData.CompanyId,
                        CompanyAdminId = requestData.LogOnUserId,
                        AddedFrom = DigibiebAddedFromType.CollectionAccess,
                        IsPreventAccessRemove = true
                    };
                    foreach (var subSite in subSiteAccess)
                    {
                        if (requestData.LibraryCollectionsAccess.Count > 0)
                        {
                            SaveCollectionAccessSubSiteBases(requestData, subSite, constructCompanyAccessSaveRequest);
                        }
                        else
                        {
                            // Remove all access
                            var removeSavedCollectionsAccessIds = _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.GetLibraryBookCollectionPublicationTitleIds(requestData.CompanyId, subSite.SiteID, requestData.Publisher);
                            if (removeSavedCollectionsAccessIds != null && removeSavedCollectionsAccessIds.Count > 0)
                            {
                                RemoveLibraryCollectionAndBookAccess(subSite, requestData, removeSavedCollectionsAccessIds);                                
                            }
                        }
                    }
                    _libraryAccessRightsManager.SaveDigibiebAccessCodes(constructCompanyAccessSaveRequest);
                    _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.CleanCollectionAccess(requestData.CompanyId, subSiteAccess.Select(x => x.SiteID).ToList());
                }
            }
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Removes the library collection access with books.
        /// </summary>
        /// <param name="subSite">The sub site.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="collectionPublicationTitleIds">The collection publication title ids.</param>
        private void RemoveLibraryCollectionAndBookAccess(CompanySiteAccessDTO subSite, LibraryBookCollectionAccessSaveRequest requestData, ICollection<int> collectionPublicationTitleIds)
        {            
            if (collectionPublicationTitleIds != null && collectionPublicationTitleIds.Count > 0 && subSite != null && requestData != null)
            {                
                var removeLibraryBookAccessCodeList = new List<string>();
                var removeCompanyAccessCodes = new List<CompanyAccessCode>();
                var libraryBookSolrDocuments = new List<SolrDocument>();
                var publicationTitles = _libraryBookCollectionAccessUnitOfWork.PublicationTitlesRepository.GetLibraryCollectionPublicationTitles(collectionPublicationTitleIds);
                if (publicationTitles != null && publicationTitles.Count > 0)
                {
                    var publishers = publicationTitles.Select(x => x.PublisherName).Distinct().ToList();
                    foreach (var publisher in publishers)
                    {
                        var librarayBooksAccessCodes = GetLibraryBookAccessCodeFromSolr(publicationTitles.Select(x => x.AccessCode).ToList(), publisher);
                        if(librarayBooksAccessCodes != null && librarayBooksAccessCodes.Count > 0)
                        {
                            var assignedLibraryBookAccessCodes = _libraryBookCollectionAccessUnitOfWork.CompanyAccessRepository.GetAssignedDigibiebAccessCodesBySubSite(subSite.SiteID, requestData.CompanyId);
                            var removeLibraryBookAccessCodes = assignedLibraryBookAccessCodes.Where(x => librarayBooksAccessCodes.Contains(x.AccessCode1)).ToList();
                            var sourceSolrDocuments = GetLibraryBookCollectionDocumentsFromSolr(removeLibraryBookAccessCodes.Select(x => x.AccessCode1).ToList(), publisher);
                            libraryBookSolrDocuments.AddRange(sourceSolrDocuments);
                            removeLibraryBookAccessCodeList.AddRange(removeLibraryBookAccessCodes.Select(x => x.AccessCode1).ToList());

                            foreach(var removeLibraryBookAccessCode in removeLibraryBookAccessCodes)
                            {                                
                                var sourceSolrDocument = sourceSolrDocuments.FirstOrDefault(x => Array.Exists(x.GetValue<string[]>(SearchIndex.AccessCode), y => y == removeLibraryBookAccessCode.AccessCode1));
                                var removeCompanyAccessCode = new CompanyAccessCode
                                {
                                    CompanyId = requestData.CompanyId,
                                    SubSiteId = subSite.SiteID,
                                    Id = removeLibraryBookAccessCode.AccessCodeID,
                                    PublisherName = publisher,
                                    PublicationTitleName = sourceSolrDocument != null ? sourceSolrDocument.GetValue<string[]>(SearchIndex.Source)[0] : string.Empty
                                };
                                removeCompanyAccessCodes.Add(removeCompanyAccessCode);
                            }
                        }
                    }
                }
                if(removeCompanyAccessCodes.Count > 0)
                {
                    RemoveLibraryBookAccess(subSite, requestData, removeLibraryBookAccessCodeList, removeCompanyAccessCodes, libraryBookSolrDocuments);
                }
                _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.Remove(requestData.CompanyId, subSite.SiteID, collectionPublicationTitleIds);
            }
        }
        
        /// <summary>
        /// Saves the collection access sub site bases.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSite">The sub site.</param>
        /// <param name="constructCompanyAccessSaveRequest">The construct company access save request.</param>
        private void SaveCollectionAccessSubSiteBases(LibraryBookCollectionAccessSaveRequest requestData, CompanySiteAccessDTO subSite, SaveCompanyAccessRightRequest constructCompanyAccessSaveRequest)
        {

            var libraryCollectionPublicationTitleIds = requestData.LibraryCollectionsAccess.Where(x => x.SiteId == subSite.SiteID).Select(x => x.PublicationTitleId).Distinct().ToList();
            var existingLibraryCollectionAccesses = _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.GetLibraryBookCollectionAccess(requestData.CompanyId, subSite.SiteID, requestData.Publisher);
            if (existingLibraryCollectionAccesses != null && existingLibraryCollectionAccesses.Count > 0 && libraryCollectionPublicationTitleIds.Count > 0)
            {
                var existingLibraryCollectionPublicationTitleIds = existingLibraryCollectionAccesses.Select(x => x.PublicationTitleId).Distinct().ToList();
                if (existingLibraryCollectionPublicationTitleIds.Count > 0)
                {
                    var newLibraryCollectionsAccess = requestData.LibraryCollectionsAccess.Where(x => !existingLibraryCollectionPublicationTitleIds.Contains(x.PublicationTitleId) && x.SiteId == subSite.SiteID).Select(x => x).ToList();
                    if (newLibraryCollectionsAccess.Count > 0)
                    {
                        SaveCollectionAccess(requestData.CompanyId, requestData.LogOnUserId, subSite.SiteID, requestData.Publisher, newLibraryCollectionsAccess, constructCompanyAccessSaveRequest);
                    }
                    UpdateCollectionAccess(requestData.CompanyId, requestData.LogOnUserId, subSite.SiteID, requestData.Publisher, existingLibraryCollectionAccesses, requestData.LibraryCollectionsAccess, constructCompanyAccessSaveRequest);
                    var removeLibraryCollectionPublicationTitleIds = existingLibraryCollectionPublicationTitleIds.Except(libraryCollectionPublicationTitleIds).ToList();
                    RemoveLibraryCollectionAndBookAccess(subSite, requestData, removeLibraryCollectionPublicationTitleIds);
                }
            }
            else
            {
                RemoveLibraryCollectionAccess(requestData, subSite, libraryCollectionPublicationTitleIds, existingLibraryCollectionAccesses);
                AddLibraryCollectionAccess(requestData, subSite, constructCompanyAccessSaveRequest, libraryCollectionPublicationTitleIds);
            }
        }

        /// <summary>
        /// Removes the library collection access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSite">The sub site.</param>
        /// <param name="libraryCollectionPublicationTitleIds">The library collection publication title ids.</param>
        /// <param name="existingLibraryCollectionAccesses">The existing library collection accesses.</param>
        private void RemoveLibraryCollectionAccess(LibraryBookCollectionAccessSaveRequest requestData, CompanySiteAccessDTO subSite, List<int> libraryCollectionPublicationTitleIds, ICollection<LibraryCollectionAccessDTO> existingLibraryCollectionAccesses)
        {
            if (existingLibraryCollectionAccesses != null && existingLibraryCollectionAccesses.Count > 0 && libraryCollectionPublicationTitleIds.Count == 0)
            {
                var existingLibraryCollectionPublicationTitleIds = existingLibraryCollectionAccesses.Select(x => x.PublicationTitleId).Distinct().ToList();
                RemoveLibraryCollectionAndBookAccess(subSite, requestData, existingLibraryCollectionPublicationTitleIds);
            }
        }

        /// <summary>
        /// Adds the library collection access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSite">The sub site.</param>
        /// <param name="constructCompanyAccessSaveRequest">The construct company access save request.</param>
        /// <param name="libraryCollectionPublicationTitleIds">The library collection publication title ids.</param>
        private void AddLibraryCollectionAccess(LibraryBookCollectionAccessSaveRequest requestData, CompanySiteAccessDTO subSite, SaveCompanyAccessRightRequest constructCompanyAccessSaveRequest, List<int> libraryCollectionPublicationTitleIds)
        {
            if (libraryCollectionPublicationTitleIds.Count > 0)
            {
                var libraryCollectionAccess = requestData.LibraryCollectionsAccess.Where(x => x.SiteId == subSite.SiteID).Select(x => x).ToList();
                SaveCollectionAccess(requestData.CompanyId, requestData.LogOnUserId, subSite.SiteID, requestData.Publisher, libraryCollectionAccess, constructCompanyAccessSaveRequest);
            }
        }

        /// <summary>
        /// Saves the collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyAdminId">The company admin identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        /// <param name="constructCompanyAccessSaveRequest">The construct company access save request.</param>
        private void SaveCollectionAccess(int companyId, int companyAdminId, int siteId, string publisher, IList<Model.BusinessModel.AccessRights.LibraryCollectionAccess> libraryCollectionAccess, SaveCompanyAccessRightRequest constructCompanyAccessSaveRequest)
        {
            foreach (var item in libraryCollectionAccess)
            {
                _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.Save(new LI.Data.Entity.LibraryCollectionAccess
                {
                    License = item.License,
                    CompanyId = companyId,
                    PublicationTitleId = item.PublicationTitleId,
                    SiteId = item.SiteId,
                    DateCreated = DateTime.Now
                });
                if (item.IsExtendLicense)
                {
                    _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.UpdateSubSiteLicense(companyId, item.PublicationTitleId);
                }
                SaveCollectionWiseBooks(companyId, companyAdminId, siteId, publisher, item, DigibiebAccessCodeActionType.Assign, constructCompanyAccessSaveRequest);
            }
        }

        /// <summary>
        /// Saves the collection wise books.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyAdminId">The company admin identifier.</param>
        /// <param name="siteId">The sub site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="constructCompanyAccessSaveRequest">The construct company access save request.</param>
        public void SaveCollectionWiseBooks(int companyId, int companyAdminId, int siteId, string publisher, Model.BusinessModel.AccessRights.LibraryCollectionAccess libraryCollectionAccess, string mode, SaveCompanyAccessRightRequest constructCompanyAccessSaveRequest)
        {
            var publicationTitle = _libraryBookCollectionAccessUnitOfWork.PublicationTitlesRepository.GetLibraryCollectionPublicationTitlesById(libraryCollectionAccess.PublicationTitleId);
            if (publicationTitle != null)
            {
                var collectionAccessCodes = GetLibraryBookAccessCodeFromSolr(new List<string> { publicationTitle.AccessCode }, publicationTitle.PublisherName);
                if (collectionAccessCodes != null && collectionAccessCodes.Count > 0)
                {
                    var assignedLibraryBookAccessCodes = _libraryBookCollectionAccessUnitOfWork.CompanyAccessRepository.GetAssignedLibraryBookAccessCodesByCompany(companyId, siteId);
                    var unAssignedAccessCodes = assignedLibraryBookAccessCodes != null && assignedLibraryBookAccessCodes.Count > 0 && string.Equals(mode, DigibiebAccessCodeActionType.Assign, StringComparison.OrdinalIgnoreCase) ? collectionAccessCodes.Except(assignedLibraryBookAccessCodes).ToList() : collectionAccessCodes;
                    var libraryBookAccessCodes = _libraryBookCollectionAccessUnitOfWork.AccessCodeRepository.GetDigibiebAccessCodes(unAssignedAccessCodes);
                    if (libraryBookAccessCodes.Count > 0)
                    {
                        var libraryCollectionAccessCodes = libraryBookAccessCodes.Select(x => x.AccessCode1).Distinct().ToList();
                        var libraryBookDocuments = GetLibraryBookCollectionDocumentsFromSolr(libraryCollectionAccessCodes, publisher);
                        ConstructCompanyAccessRightRequest(companyId, companyAdminId, siteId, libraryCollectionAccess, libraryBookDocuments, libraryBookAccessCodes, constructCompanyAccessSaveRequest);
                    }
                }
            }
        }

        /// <summary>
        /// Constructs Company Access right request request.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyAdminId">The company admin identifier.</param>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="digibiebDocuments">The digibieb documents.</param>
        /// <param name="libraryBookAccessCodes">The digibieb access codes.</param>
        /// <param name="constructRequest">The request data.</param>
        private static void ConstructCompanyAccessRightRequest(int companyId, int companyAdminId, int siteId, Model.BusinessModel.AccessRights.LibraryCollectionAccess libraryCollectionAccess, IList<SolrDocument> digibiebDocuments, ICollection<LI.Data.Entity.AccessCode> libraryBookAccessCodes, SaveCompanyAccessRightRequest constructRequest)
        {
            foreach (var accessCode in libraryBookAccessCodes)
            {
                var solrDocument = digibiebDocuments.FirstOrDefault(x => Array.Exists(x.GetValue<string[]>(SearchIndex.AccessCode), y => y == accessCode.AccessCode1));
                if (solrDocument != null)
                {
                    var sourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId);
                    var publisher = solrDocument.GetValue<string>(SearchIndex.Publisher);
                    constructRequest.AccessCodes.Add(new CompanyAccessCode { Id = accessCode.AccessCodeID, SubSiteId = siteId, HasAccessToAll = true, CompanyId = companyId, IsExcluded = false, License = libraryCollectionAccess.License, PublisherName = solrDocument.GetValue<string>(SearchIndex.Publisher), PublicationTitleName = solrDocument.GetValue<string[]>(SearchIndex.Source)[0] });
                    if (constructRequest.BookLicenses.Count > 0)
                    {
                        var isNotDuplicate = constructRequest.BookLicenses.FirstOrDefault(x => x.SourceId == sourceId && x.CompanyId == companyId && x.License == libraryCollectionAccess.License);
                        if (isNotDuplicate == null)
                        {
                            constructRequest.BookLicenses.Add(new BookLicense { SourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId), License = libraryCollectionAccess.License, AddedBy = companyAdminId, CompanyId = companyId, ExtendLicense = libraryCollectionAccess.IsExtendLicense });
                        }
                    }
                    else
                    {
                        constructRequest.BookLicenses.Add(new BookLicense { SourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId), License = libraryCollectionAccess.License, AddedBy = companyAdminId, CompanyId = companyId, ExtendLicense = libraryCollectionAccess.IsExtendLicense });
                    }
                    if (constructRequest.BookAccess.Count > 0)
                    {
                        var isNotDuplicate = constructRequest.BookAccess.FirstOrDefault(x => x.SourceId == sourceId && x.AccessCodeId == accessCode.AccessCodeID && x.License == libraryCollectionAccess.License && x.Publisher.Equals(publisher, StringComparison.OrdinalIgnoreCase));
                        if (isNotDuplicate == null)
                        {
                            constructRequest.BookAccess.Add(new DigibiebBookAccess { AccessCodeId = accessCode.AccessCodeID, License = libraryCollectionAccess.License, Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher), Source = solrDocument.GetValue<string[]>(SearchIndex.Source)[0], Title = solrDocument.GetValue<string[]>(SearchIndex.Source)[0], Price = (decimal)0.0, AddedFrom = constructRequest.AddedFrom, SourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId) });
                        }
                    }
                    else
                    {
                        constructRequest.BookAccess.Add(new DigibiebBookAccess { AccessCodeId = accessCode.AccessCodeID, License = libraryCollectionAccess.License, Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher), Source = solrDocument.GetValue<string[]>(SearchIndex.Source)[0], Title = solrDocument.GetValue<string[]>(SearchIndex.Source)[0], Price = (decimal)0.0, AddedFrom = constructRequest.AddedFrom, SourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId) });
                    }
                }
            }
        }

        /// <summary>
        /// Updates the collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyAdminId">The company admin identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="savedCollectionsAccess">The saved collections access.</param>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        /// <param name="constructCompanyAccessSaveRequest">The construct company access save request.</param>
        private void UpdateCollectionAccess(int companyId, int companyAdminId, int siteId, string publisher, IEnumerable<LI.Data.Entity.LibraryCollectionAccess> savedCollectionsAccess, ICollection<Model.BusinessModel.AccessRights.LibraryCollectionAccess> libraryCollectionAccess, SaveCompanyAccessRightRequest constructCompanyAccessSaveRequest)
        {
            var updateCollections = new Collection<Model.BusinessModel.AccessRights.LibraryCollectionAccess>();
            foreach (var item in savedCollectionsAccess)
            {
                var updateCollectionAccess = libraryCollectionAccess.FirstOrDefault(x => x.PublicationTitleId == item.PublicationTitleId && x.SiteId == siteId && (x.License != item.License || x.IsExtendLicense));
                if (updateCollectionAccess != null)
                {
                    updateCollections.Add(updateCollectionAccess);
                }
            }
            if (updateCollections.Count > 0)
            {
                foreach (var item in updateCollections)
                {
                    _libraryBookCollectionAccessUnitOfWork.LibraryCollectionAccessRepository.Update(companyId, siteId, item.PublicationTitleId, item.License);
                    SaveCollectionWiseBooks(companyId, companyAdminId, siteId, publisher, item, DigibiebAccessCodeActionType.Change, constructCompanyAccessSaveRequest);
                }
            }

        }

        /// <summary>
        /// Gets library book access codes used as collection from Solr.
        /// </summary>
        /// <param name="bookCollectionAccess">The book collection access.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns></returns>
        private IList<string> GetLibraryBookAccessCodeFromSolr(ICollection<string> bookCollectionAccess, string publisher)
        {
            var accessCodes = new List<string>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),                    
                    new SolrFieldQuery(SearchIndex.Publisher, publisher)
                },
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrJsonFacet(SearchIndex.AccessCode, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters(SearchIndex.AccessCode)
                            {
                                Limit = -1,
                                MinCount = 1,
                                Prefix = DigibiebAccessCode.DigibiebAccessCodePrefix
                            }
                        }
                    }
                }
            };
            if (bookCollectionAccess != null && bookCollectionAccess.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, bookCollectionAccess));
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.JsonFacet != null && result.JsonFacet.Facets.Count > 0 && result.JsonFacet.Facets.ContainsKey(SearchIndex.AccessCode))
            {
                accessCodes.AddRange(from document in result.JsonFacet.Facets[SearchIndex.AccessCode].Buckets select document.Value);
            }
            return accessCodes;
        }

        /// <summary>
        /// Gets the library book collection documents from solr.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection documents for specified access codes.
        /// </returns>
        private IList<SolrDocument> GetLibraryBookCollectionDocumentsFromSolr(ICollection<string> accessCodes, string publisher)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = accessCodes.Count,
                Fields = new[] { SearchIndex.AccessCode, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.SourceId, SearchIndex.BookPrice },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrFieldQuery(SearchIndex.Publisher, publisher)
                }
            };
            if (accessCodes.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes) { Operator = QueryOperator.Or });
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.Documents;
        }

        /// <summary>
        /// Removes the library book access.
        /// </summary>
        /// <param name="subSite">The sub site.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="removeLibraryBookAccessCodeList">The remove library book access code list.</param>
        /// <param name="removeCompanyAccessCodes">The remove company access codes.</param>
        /// <param name="libraryBookSolrDocuments">The library book solr documents.</param>
        private void RemoveLibraryBookAccess(CompanySiteAccessDTO subSite, LibraryBookCollectionAccessSaveRequest requestData, List<string> removeLibraryBookAccessCodeList, List<CompanyAccessCode> removeCompanyAccessCodes, List<SolrDocument> libraryBookSolrDocuments)
        {
            var saveCompanyAccessRightRequest = new SaveCompanyAccessRightRequest
            {
                CompanyId = requestData.CompanyId,
                CompanyAdminId = requestData.LogOnUserId,
                AddedFrom = DigibiebAddedFromType.CollectionAccess
            };
            var status = _libraryAccessRightsManager.RemoveLibraryBookAccess(removeCompanyAccessCodes, saveCompanyAccessRightRequest, subSite);
            if (string.Equals(status, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var sourceIds = new List<int?>();
                RemoveBookPurchase(requestData, removeLibraryBookAccessCodeList, libraryBookSolrDocuments, sourceIds);
                if (sourceIds.Count > 0)
                {
                    _libraryBookCollectionAccessUnitOfWork.BookLicenseRepository.RemoveLicense(requestData.CompanyId, sourceIds);
                    _libraryBookCollectionAccessUnitOfWork.BookReadingLockRepository.DeleteBookUserLockBySources(sourceIds, requestData.CompanyId);
                }
            }
        }

        /// <summary>
        /// Removes the book purchase.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="removeLibraryBookAccessCodeList">The remove library book access code list.</param>
        /// <param name="libraryBookSolrDocuments">The library book solr documents.</param>
        /// <param name="sourceIds">The source ids.</param>
        private void RemoveBookPurchase(LibraryBookCollectionAccessSaveRequest requestData, List<string> removeLibraryBookAccessCodeList, List<SolrDocument> libraryBookSolrDocuments, List<int?> sourceIds)
        {
            var assignedLibraryBookAccessCodes = _libraryBookCollectionAccessUnitOfWork.CompanyAccessRepository.GetAssignedDigibiebAccessCodesByCompany(requestData.CompanyId);
            var removedAccessCodes = assignedLibraryBookAccessCodes != null && assignedLibraryBookAccessCodes.Count > 0 ? removeLibraryBookAccessCodeList.Select(x => x).Distinct().Except(assignedLibraryBookAccessCodes.Select(x => x.AccessCode1).Distinct()).ToList() : removeLibraryBookAccessCodeList;
            foreach (var accessCode in removedAccessCodes)
            {
                var sourceDocument = libraryBookSolrDocuments.Find(x => Array.Exists(x.GetValue<string[]>(SearchIndex.AccessCode), y => y == accessCode));
                if (sourceDocument != null)
                {
                    var sourceId = sourceDocument.GetValue<int?>(SearchIndex.SourceId);
                    if (sourceId.HasValue)
                    {
                        sourceIds.Add(sourceId.Value);
                        _libraryBookCollectionAccessUnitOfWork.BookPurchaseRepository.SaveBook(new BookPurchase { CompanyId = requestData.CompanyId, License = 0, Publisher = sourceDocument.GetValue<string>(SearchIndex.Publisher), Price = Convert.ToDecimal(sourceDocument.GetValue<float?>(SearchIndex.BookPrice), CultureInfo.InvariantCulture), AddedBy = requestData.LogOnUserId, AddedFrom = DigibiebAddedFromType.CollectionAccess, PurchasedDate = DateTime.Now, Remarks = DigibiebAccessCodeActionType.Remove, SourceId = sourceId });
                    }
                }
            }
        }

        #endregion
    }
}
