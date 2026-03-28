using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.AccessRights;
using LI.Model.BusinessModel.AccessRights;
using LI.SolrClient;
using LI.SolrClient.Configuration;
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
    /// User level access rights provider class
    /// </summary>
    public class UserLevelAccessRightsProvider : BusinessBase, IUserLevelAccessRightsProvider
    {
        #region Member variables

        /// <summary>
        /// The access right unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The internal knowhow access code provider
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserLevelAccessRightsProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public UserLevelAccessRightsProvider(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, ISolrSearcher solrSearcher)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access codes mapped to user 
        /// </returns>
        public ICollection<UserLevelAccessCode> GetAccessCodesByUser(int companyId, int userId, string searchText)
        {
            ICollection<UserLevelAccessCode> accessCodes = new List<UserLevelAccessCode>();
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var userAccessCodes = _accessRightUnitOfWork.UserLevelAccessRepository.GetAccessCodesByUser(userId);
            if (userAccessCodes.HasData())
            {
                var assignedCodes = userAccessCodes.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")).Distinct().ToList();
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    var searchedCodes = GetSearchedAccessCodesByUser(assignedCodes, searchText.Trim());
                    if (searchedCodes != null)
                    {
                        var searchedAssignedCodes = searchedCodes.Distinct().ToList();
                        var filteredAssignedCodes = searchedAssignedCodes.Intersect(assignedCodes).ToList();
                        assignedCodes = filteredAssignedCodes;
                    }
                }
                if (assignedCodes.Count > 0)
                {
                    var publicationDetails = GetPublicationDetail(assignedCodes);
                    foreach (var assignedCode in assignedCodes)
                    {
                        var accessCode = userAccessCodes.Tables[0].AsEnumerable().FirstOrDefault(x => x.Field<string>("AccessCode").Equals(assignedCode));
                        if (accessCode != null)
                        {
                            var accessCodeId = accessCode.Field<int>("AccessCodeId");
                            var subSiteIds = userAccessCodes.Tables[0].AsEnumerable().Where(x => x.Field<string>("AccessCode").Equals(assignedCode)).Select(x => x.Field<int>("SiteID")).ToList();
                            var companySubSites = GetSubSitesByCompany(companyId, subSiteIds);
                            if (companySubSites.Count > 0)
                            {
                                var userLevelAccess = new UserLevelAccessCode()
                                {
                                    Id = accessCodeId,
                                    AccessCode = assignedCode,
                                    HasAccess = true,
                                };
                                if (companySubSites.Count > 1)
                                {
                                    userLevelAccess.SubSites.AddRange(companySubSites);
                                }
                                userLevelAccess.HasAccess = companySubSites.Any(x => x.HasAccess);
                                var accessCodePublicationDetails = publicationDetails.Where(x => x.AccessCode.Contains(assignedCode)).ToList();
                                if (accessCodePublicationDetails.Count > 0)
                                {
                                    userLevelAccess.Publisher = accessCodePublicationDetails[0].Publisher;
                                    var publicationTitle = string.Join(", ", accessCodePublicationDetails.Select(x => x.PrimaryTitle).Distinct().Take(10).ToArray());
                                    if (accessCodePublicationDetails.Count > 10)
                                    {
                                        publicationTitle = publicationTitle + "[...]";
                                    }
                                    userLevelAccess.PublicationTitle = publicationTitle;
                                }
                                accessCodes.Add(userLevelAccess);
                            }
                        }
                    }
                }
            }
            return accessCodes;
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        public SearchAccessCodeResponse GetAccessCodes(int companyId, int userId, string searchText)
        {
            var searchAccessCodeResponse = new SearchAccessCodeResponse
            {
                UserAccessCodes = new List<UserLevelAccessCode>()
            };
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var userAccessCodes = _accessRightUnitOfWork.UserLevelAccessRepository.GetAccessCodesByUser(userId);
            var assignedCodes = new List<string>();
            if (userAccessCodes.HasData())
            {
                assignedCodes = userAccessCodes.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")).Distinct().ToList();
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var searchedCodes = GetSearchedAccessCodes(searchText.Trim());
                if (searchedCodes != null && searchedCodes.Count > 0)
                {
                    var searchedAssignedCodes = searchedCodes.Distinct().ToList();
                    var filteredAssignedCodes = searchedAssignedCodes.Except(assignedCodes).ToList();
                    assignedCodes = filteredAssignedCodes;
                    if (assignedCodes.Count > 0)
                    {
                        var publicationDetails = GetPublicationDetail(assignedCodes);
                        var searchedAccessCodes = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodes(assignedCodes);
                        var accessCodes = searchedAccessCodes.Where(x => !x.AccessCode1.StartsWith(DigibiebAccessCode.CollectionAccessCodePrefix, StringComparison.OrdinalIgnoreCase)).ToList();
                        if (accessCodes.Count > 0)
                        {
                            foreach (var assignedCode in assignedCodes)
                            {
                                var companySubSites = GetSubSitesByCompany(companyId, null);
                                var accessCode = accessCodes.Find(x => x.AccessCode1.Equals(assignedCode));
                                if (accessCode != null)
                                {
                                    var userLevelAccess = new UserLevelAccessCode()
                                    {
                                        Id = accessCode.AccessCodeID,
                                        AccessCode = assignedCode,
                                        HasAccess = false,
                                    };
                                    userLevelAccess.SubSites.AddRange(companySubSites);
                                    var accessCodePublicationDetails = publicationDetails.Where(x => x.AccessCode.Contains(assignedCode)).ToList();
                                    if (accessCodePublicationDetails.Count > 0)
                                    {
                                        userLevelAccess.Publisher = accessCodePublicationDetails[0].Publisher;
                                        var publicationTitle = string.Join(", ", accessCodePublicationDetails.Select(x => x.PrimaryTitle).Distinct().Take(10).ToArray());
                                        if (accessCodePublicationDetails.Count > 10)
                                        {
                                            publicationTitle = publicationTitle + "[...]";
                                        }
                                        userLevelAccess.PublicationTitle = publicationTitle;
                                    }
                                    searchAccessCodeResponse.UserAccessCodes.Add(userLevelAccess);
                                }
                            }
                            searchAccessCodeResponse.Status = AccessRightResponseStatus.Success;
                        }
                        else
                        {
                            searchAccessCodeResponse.Status = AccessRightResponseStatus.Invalid;
                        }
                    }
                    else
                    {
                        searchAccessCodeResponse.Status = AccessRightResponseStatus.UnSuccess;
                    }
                }
                else
                {
                    searchAccessCodeResponse.Status = AccessRightResponseStatus.Invalid;
                }
            }
            return searchAccessCodeResponse;
        }

        /// <summary>
        /// Determines whether the user has access based on user level.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        public bool HasAccessBasedOnUserLevel(int userId, string source)
        {
            var accessCodes = GetLibraryBookAccessCodesFromSolr(source);
            return accessCodes.HasItem() && _accessRightUnitOfWork.UserLevelAccessRepository.IsAccessCodeExist(userId, accessCodes);
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access codes that contains search text
        /// </returns>
        private ICollection<string> GetSearchedAccessCodesByUser(ICollection<string> accessCodes, string searchText)
        {
            var filteredAccessCodes = new List<string>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = ConstructSolrQuery(accessCodes, searchText);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.AccessCode))
            {
                filteredAccessCodes.AddRange(result.FacetFields[SearchIndex.AccessCode].OrderBy(x => x.Key).Select(item => item.Key));
            }
            return filteredAccessCodes;
        }

        /// <summary>
        /// Constructs the solr query.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Query builder
        /// </returns>
        private QueryBuilder ConstructSolrQuery(ICollection<string> accessCodes, string searchText)
        {
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.AccessCode)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes){Operator = QueryOperator.Or},
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = searchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
                    queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
                if (!string.IsNullOrWhiteSpace(solrFixedParameters))
                {
                    queryBuilder.ParseQueryString(solrFixedParameters);
                }
                queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
                {
                    new SolrQuery("*")
                };
                queryBuilder.FilterQueries.Add(new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                {
                    new SolrContainQuery(SearchIndex.AccessCode, searchText),
                    new SolrQuery(string.Format(CultureInfo.InvariantCulture, "({0})", queryConstructor.Query))
                }, QueryOperator.Or));
            }

            return queryBuilder;
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access codes that contains search text
        /// </returns>
        private ICollection<string> GetSearchedAccessCodes(string searchText)
        {
            var filteredAccessCodes = new List<string>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.AccessCode)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                },
            };
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { TitleQuery = searchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
                    queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
                if (!string.IsNullOrWhiteSpace(solrFixedParameters))
                {
                    queryBuilder.ParseQueryString(solrFixedParameters);
                }
                queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
                {
                    new SolrQuery("*")
                };
                queryBuilder.FilterQueries.Add(new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.AccessCode, searchText),
                    new SolrQuery(string.Format(CultureInfo.InvariantCulture, "({0})", queryConstructor.Query))
                }, QueryOperator.Or));
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.AccessCode))
            {
                filteredAccessCodes.AddRange(result.FacetFields[SearchIndex.AccessCode].OrderBy(x => x.Key).Select(item => item.Key));
            }
            return filteredAccessCodes;
        }

        /// <summary>
        /// Gets the publication details.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns list of publication detail based on access codes.
        /// </returns>
        private ICollection<PublicationDetail> GetPublicationDetail(ICollection<string> accessCodes)
        {
            var publicationDetails = new List<PublicationDetail>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var documentCount = 0;
            var rows = 100;
            do
            {
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = start,
                    Rows = rows,
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes),
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                    },
                    Fields = new[] { SearchIndex.Publisher, SearchIndex.PrimaryTitle, SearchIndex.AccessCode }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.Documents.HasItem())
                {
                    publicationDetails.AddRange(result.Documents.Select(x =>
                    {
                        var publicationDetail = new PublicationDetail()
                        {
                            Publisher = x.GetValue<string>(SearchIndex.Publisher),
                            PrimaryTitle = x.GetValue<string>(SearchIndex.PrimaryTitle)
                        };
                        publicationDetail.AccessCode.AddRange(x.GetValue<string[]>(SearchIndex.AccessCode));
                        return publicationDetail;
                    }));
                    if (start == 0)
                    {
                        totalDocuments = result.NumberFound;
                    }
                    documentCount = documentCount + result.Documents.Count;
                    start = start + rows;
                }
                else
                {
                    break;
                }
            } while (totalDocuments > documentCount);

            return publicationDetails;
        }

        /// <summary>
        /// Gets the sub sites by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteIds">The sub site ids.</param>
        /// <returns>
        /// Returns sub sites mapped to company.
        /// </returns>
        private ICollection<UserLevelSubSiteAccess> GetSubSitesByCompany(int companyId, List<int> subSiteIds)
        {
            var subSiteAccesses = new List<UserLevelSubSiteAccess>();
            var subSites = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId);
            if (subSites.HasData())
            {
                subSiteAccesses.AddRange(from DataRow subSite in subSites.Tables[0].Rows select new UserLevelSubSiteAccess() { SubSiteId = subSite.Field<int>("SiteID"), SubSiteCode = subSite.Field<string>("Code"), HasAccess = subSiteIds != null && subSiteIds.Contains(subSite.Field<int>("SiteID")) });
            }
            return subSiteAccesses;
        }

        /// <summary>
        /// Gets the library book access codes from solr.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>Returns the library book access codes from solr.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        private IList<string> GetLibraryBookAccessCodesFromSolr(string source)
        {
            var accessCodeList = new List<string>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.AccessCode },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrStartWithQuery(SearchIndex.AccessCode, DigibiebAccessCode.DigibiebAccessCodePrefix),
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrFieldQuery(SearchIndex.Source, source)
                },
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrJsonFacet(SearchIndex.AccessCode, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters(SearchIndex.AccessCode) { Limit = -1,MinCount = 1, Prefix = DigibiebAccessCode.DigibiebAccessCodePrefix }
                        }
                    }
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.NumberFound > 0)
            {
                var accessCodes = result.Documents.FirstOrDefault().GetValue<string[]>(SearchIndex.AccessCode);
                var accessCode = Array.Find(accessCodes, y => y.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrWhiteSpace(accessCode))
                {
                    accessCodeList.Add(accessCode);
                }
            }
            return accessCodeList;
        }

        #endregion
    }
}
