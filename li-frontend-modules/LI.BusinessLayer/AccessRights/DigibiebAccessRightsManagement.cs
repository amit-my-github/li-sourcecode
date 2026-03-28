using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Library;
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
using System.Text;


namespace LI.BusinessLayer.AccessRights
{

    /// <summary>
    /// Digibieb access rights management class
    /// </summary>
    public class DigibiebAccessRightsManagement : BusinessBase, IDigibiebAccessRightsManagement
    {
        #region Member variables

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The library collection access repository
        /// </summary>
        private readonly ILibraryCollectionAccessRepository _libraryCollectionAccessRepository;

        /// <summary>
        /// The internal knowhow access code provider
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The _authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The library access rights manager
        /// </summary>
        private readonly ILibraryAccessRightsManager _libraryAccessRightsManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CompanyAccessRightsProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="libraryCollectionAccessRepository">The library collection access repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="libraryAccessRightsManager">The library access rights manager.</param>
        public DigibiebAccessRightsManagement(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, ILibraryCollectionAccessRepository libraryCollectionAccessRepository, ISolrSearcher solrSearcher, IAuthorizer authorizer, IAccessCodeCache accessCodeCache, ILibraryAccessRightsManager libraryAccessRightsManager)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _libraryCollectionAccessRepository = libraryCollectionAccessRepository;
            _solrSearcher = solrSearcher;
            _authorizer = authorizer;
            _accessCodeCache = accessCodeCache;
            _libraryAccessRightsManager = libraryAccessRightsManager;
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
            _authorizer.SubSiteCode = subSiteCode;
            _libraryAccessRightsManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _authorizer.UiCultureCode = uiCultureCode;
            _libraryAccessRightsManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Accesses the code cache for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireAccessCodeByCompany(int companyId)
        {
            _accessCodeCache.ExpireCompanyAccessCodeCache(companyId);
            _accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(companyId);
            _accessCodeCache.ExpireCompanyExcludedAccessCodeCache(companyId);
        }

        /// <summary>
        /// Removes the digibieb access codes.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns access code change
        /// </returns>
        public string RemoveDigibiebAccessCodes(ICollection<CompanyAccessCode> accessCodes)
        {
            var accessCodeChanges = new StringBuilder();
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            if (accessCodes != null && accessCodes.HasItem())
            {
                var accessCodeNames = new List<string>();
                var solrCollectionAccessCodes = new List<string>();
                var accessCodeList = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodesDetails(accessCodes.Select(x => x.Id).ToList());
                accessCodeNames.AddRange(accessCodeList.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")));
                var results = GetLibraryBookAccessCodeFromSolr(accessCodeNames);
                if (results != null && results.NumberFound > 0)
                {
                    solrCollectionAccessCodes = results.Documents.SelectMany(x => x.GetValue<string[]>(SearchIndex.AccessCode).Where(y => y.StartsWith(DigibiebAccessCode.CollectionAccessCodePrefix, StringComparison.OrdinalIgnoreCase))).ToList();
                }
                RemoveAccessCode(accessCodes, accessCodeList, results, solrCollectionAccessCodes);
                accessCodeChanges.Append(GetAccessCodeChangesForCompany(accessCodes, DigibiebAccessCodeActionType.Remove));
            }
            return accessCodeChanges.ToString();
        }

        /// <summary>
        /// Imports the access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return status with Non-license and non-Isbn data
        /// </returns>
        public ImportDigibiebAccessResponse ImportAccess(ImportDigibiebAccessRequest request)
        {
            if (request == null)
            {
                return new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.NoAccess };
            }
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            if (!request.DigibiebImportItems.HasItem()) return new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.NoAccess };
            var digibiebAccessCodes = _accessRightUnitOfWork.AccessCodeRepository.GetDigibiebAccessCodes();
            if (!digibiebAccessCodes.HasItem()) return new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.NoAccess };
            var subSiteAccess = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(request.CompanyId);
            if (!subSiteAccess.HasData()) return new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.NoAccess };
            var digibiebDocuments = GetDigibiebDocumentsForImport(request.DigibiebImportItems.Select(x => DigibiebAccessCode.DigibiebAccessCodePrefix + x.Isbn).ToList());
            var responseData = SaveImportedDigibiebAccessCode(request, digibiebDocuments, digibiebAccessCodes, subSiteAccess);


            return responseData;
        }

        /// <summary>
        /// Saves the imported digibieb access code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="digibiebDocuments">The digibieb documents.</param>
        /// <param name="digibiebAccessCodes">The digibieb access codes.</param>
        /// <param name="subSiteAccess">The sub site access.</param>
        /// <returns>
        /// Returns Import digibieb access response
        /// </returns>
        private ImportDigibiebAccessResponse SaveImportedDigibiebAccessCode(ImportDigibiebAccessRequest request, IList<SolrDocument> digibiebDocuments, ICollection<LI.Data.Entity.DTO.AccessCodesDTO> digibiebAccessCodes, DataSet subSiteAccess)
        {
            var responseData = new ImportDigibiebAccessResponse();

            if (request != null && !string.IsNullOrWhiteSpace(request.ImportOption) && (string.Equals(request.ImportOption, DigibiebAddedFromType.Access, StringComparison.OrdinalIgnoreCase) || string.Equals(request.ImportOption, DigibiebAddedFromType.AnnualPackage, StringComparison.OrdinalIgnoreCase)))
            {
                if (digibiebDocuments.HasItem())
                {
                    var requestData = new SaveCompanyAccessRightRequest
                    {
                        CompanyId = request.CompanyId,
                        CompanyAdminId = request.LogOnUserId,
                        AddedFrom = request.ImportOption.ToUpper(CultureInfo.InvariantCulture)
                    };
                    var failedAccessCodes = SaveImportedAccessCode(request, digibiebDocuments, digibiebAccessCodes, subSiteAccess, requestData);
                    if (failedAccessCodes.HasItem())
                    {
                        responseData.FailedDigibiebAccesses.AddRange(failedAccessCodes);
                    }
                    var notSavedAccessCode = CheckSubSiteCodeAndLicense(request);
                    if (notSavedAccessCode.HasItem())
                    {
                        responseData.NotSavedDigibiebAccesses.AddRange(notSavedAccessCode);
                    }
                    responseData.Status = _libraryAccessRightsManager.SaveDigibiebAccessCodes(requestData);
                }
                else
                {
                    responseData.Status = AccessRightResponseStatus.ImportInvalidIsbn;
                    responseData.FailedDigibiebAccesses.AddRange(request.DigibiebImportItems.Select(x => x.Isbn).ToList());
                }
            }
            return responseData;
        }

        /// <summary>
        /// Saves the imported access code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="digibiebDocuments">The digibieb documents.</param>
        /// <param name="digibiebAccessCodes">The digibieb access codes.</param>
        /// <param name="subSiteAccess">The sub site access.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns failed access code 
        /// </returns>
        private static ICollection<string> SaveImportedAccessCode(ImportDigibiebAccessRequest request, IList<SolrDocument> digibiebDocuments, ICollection<LI.Data.Entity.DTO.AccessCodesDTO> digibiebAccessCodes, DataSet subSiteAccess, SaveCompanyAccessRightRequest requestData)
        {
            var failedDigibiebAccesses = new List<string>();
            foreach (var item in request.DigibiebImportItems)
            {
                var isAdded = false;
                foreach (var subSiteCode in item.SubSiteCodes)
                {
                    var subSite = subSiteAccess.Tables[0].AsEnumerable().FirstOrDefault(x => string.Equals(x.Field<string>("Code"), subSiteCode, StringComparison.Ordinal));
                    var accessCode = digibiebAccessCodes.FirstOrDefault(x => string.Equals(x.AccessCode1, DigibiebAccessCode.DigibiebAccessCodePrefix + item.Isbn, StringComparison.Ordinal));
                    var solrDocument = digibiebDocuments.FirstOrDefault(x => x.GetValue<string[]>(SearchIndex.AccessCode).Contains(DigibiebAccessCode.DigibiebAccessCodePrefix + item.Isbn));
                    if (subSite != null && accessCode != null && solrDocument != null)
                    {

                        var price = solrDocument.GetValue<float?>(SearchIndex.BookPrice);
                        requestData.AccessCodes.Add(new CompanyAccessCode { Id = accessCode.AccessCodeID, SubSiteId = subSite.Field<int>("SiteID"), HasAccessToAll = true, CompanyId = request.CompanyId, IsExcluded = false, License = item.License, PublisherName = solrDocument.GetValue<string>(SearchIndex.Publisher), PublicationTitleName = solrDocument.GetValue<string[]>(SearchIndex.Source)[0] });
                        if (isAdded) continue;
                        requestData.BookLicenses.Add(new BookLicense { License = item.License, AddedBy = request.LogOnUserId, CompanyId = request.CompanyId, ExtendLicense = true, SourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId) });
                        requestData.BookAccess.Add(new DigibiebBookAccess { AccessCodeId = accessCode.AccessCodeID, License = item.License, Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher), Source = solrDocument.GetValue<string[]>(SearchIndex.Source)[0], Title = solrDocument.GetValue<string[]>(SearchIndex.Source)[0], Price = price.HasValue ? Convert.ToDecimal(price.Value, CultureInfo.InvariantCulture) : 0, AddedFrom = requestData.AddedFrom, SourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId) });
                    }
                    else
                    {
                        if (isAdded) continue;
                        failedDigibiebAccesses.Add(item.Isbn);
                    }
                    isAdded = true;
                }
            }
            return failedDigibiebAccesses;
        }

        /// <summary>
        /// Checks the sub site code and license.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        private static ICollection<string> CheckSubSiteCodeAndLicense(ImportDigibiebAccessRequest request)
        {
            return request.DigibiebImportItems.Where(x => x.SubSiteCodes?.Count == 0).Where(x => x.License > 0).Select(x => x.Isbn).ToList();

        }

        /// <summary>
        /// Gets the digibieb documents for import.
        /// </summary>
        /// <param name="accessCodeList">The access code list.</param>
        /// <returns>
        /// Returns digibieb documents
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        private IList<SolrDocument> GetDigibiebDocumentsForImport(ICollection<string> accessCodeList)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = accessCodeList.Count,
                Fields = new[] { SearchIndex.AccessCode, SearchIndex.Source, SearchIndex.BookPrice, SearchIndex.Publisher, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrStartWithQuery(SearchIndex.AccessCode, DigibiebAccessCode.DigibiebAccessCodePrefix),
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            if (accessCodeList.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodeList) { Operator = QueryOperator.Or });
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.Documents;
        }

        /// <summary>
        /// Gets the access code changes for company.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="action">The action.</param>
        /// <returns>
        /// Returns access code changed details
        /// </returns>
        private static string GetAccessCodeChangesForCompany(ICollection<CompanyAccessCode> accessCodes, string action)
        {
            var changeMade = new StringBuilder();
            if (accessCodes.HasItem())
            {
                foreach (var item in accessCodes)
                {
                    switch (action)
                    {
                        case DigibiebAccessCodeActionType.Remove:
                            changeMade.Append(CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.AccessOff + ", ");
                            break;
                    }
                    changeMade.Append(AuditTrail.PublisherName + item.PublisherName + ", ");
                    changeMade.Append(AuditTrail.PublicationTitleName + item.PublicationTitleName + ", ");
                    switch (action)
                    {
                        case DigibiebAccessCodeActionType.Remove:
                            changeMade.Append(CompanyLoggingInfo.License + CompanyLoggingInfo.LicenseRemove + ", ");
                            break;
                    }
                    changeMade.Append(CompanyLoggingInfo.BookLicense + item.License.ToString(CultureInfo.InvariantCulture));
                }
            }
            return changeMade.ToString();
        }


        /// <summary>
        /// Removes the access code.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="accessCodeList">The access code list.</param>
        /// <param name="results">The results.</param>
        /// <param name="solrCollectionAccessCodes">The solr collection access codes.</param>
        private void RemoveAccessCode(ICollection<CompanyAccessCode> accessCodes, DataSet accessCodeList, SolrResult results, List<string> solrCollectionAccessCodes)
        {
            var accessToCollectionAccessCodes = _libraryCollectionAccessRepository.AccessToCollection(accessCodes.Select(x => x.CompanyId).First(), solrCollectionAccessCodes);
            var accessToBookContractIds = _accessRightUnitOfWork.BookContractRepository.AccessToBookContract(accessCodes.Select(x => x.Id).ToList(), accessCodes.Select(x => x.CompanyId).First());
            foreach (var item in accessCodes)
            {
                var solrAccessCodes = new List<string>();
                var resultItem = new List<string>();
                var accessCodeName = accessCodeList.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeId") == item.Id).Select(x => x.Field<string>("AccessCode")).First();
                if (results != null && results.NumberFound > 0)
                {
                    solrAccessCodes = results.Documents.Where(x => x.GetValue<string[]>(SearchIndex.AccessCode).Contains(accessCodeName)).SelectMany(y => y.GetValue<string[]>(SearchIndex.AccessCode)).ToList();
                }
                if (accessToCollectionAccessCodes.HasItem())
                {
                    resultItem = solrAccessCodes.Intersect(accessToCollectionAccessCodes).ToList();
                }
                if ((accessToBookContractIds.HasItem() && accessToBookContractIds.Contains(item.Id)) || resultItem.HasItem())
                {
                    _accessRightUnitOfWork.CompanyAccessRepository.ExcludeAccessCodes(item.CompanyId, item.Id);
                }
                else
                {
                    _accessRightUnitOfWork.CompanyAccessRepository.RemoveAccessCodes(item.CompanyId, item.Id);
                }
            }
        }

        /// <summary>
        /// Gets the library book access code from solrs.
        /// </summary>
        /// <param name="accessCodeList">The access code list.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetLibraryBookAccessCodeFromSolr(ICollection<string> accessCodeList)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = accessCodeList.Count,
                Fields = new[] { SearchIndex.AccessCode },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                },
            };
            if (accessCodeList.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodeList) { Operator = QueryOperator.Or });
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }
        #endregion
    }
}
