using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using LI.Resources.Localization;
using LI.ServiceProxy;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Search;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Configuration;
using LI.WebApi.Core.Security;
using LI.WebApi.Models.Version1.Search.Navigation;
using LI.WebApi.Models.Version1.Search.SpecialFeature;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net;
using Document = LI.WebApi.Models.Version1.Search.Document;
using SearchRequest = LI.WebApi.Models.Version1.Search.SearchRequest;
using SearchResponse = LI.WebApi.Models.Version1.Search.SearchResponse;

namespace LI.WebApi.Implementation.Search
{
    /// <summary>
    /// Search service class
    /// </summary>
    public class SearchService : ImplementationBase, ISearchService
    {
        #region Member variables

        /// <summary>
        /// The logging service
        /// </summary>
        private readonly ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The text search service
        /// </summary>
        private readonly ITextSearchServiceProxy _textSearchService;

        /// <summary>
        /// The special feature search service
        /// </summary>
        private readonly ISpecialFeatureSearchServiceProxy _specialFeatureSearchService;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchService" /> class.
        /// </summary>
        /// <param name="loggingServiceProxy">The logging service proxy.</param>
        /// <param name="textSearchService">The text search service.</param>
        /// <param name="specialFeatureSearchService">The special feature search service.</param>
        public SearchService(ILoggingServiceProxy loggingServiceProxy, ITextSearchServiceProxy textSearchService, ISpecialFeatureSearchServiceProxy specialFeatureSearchService)
        {
            _loggingServiceProxy = loggingServiceProxy;
            _textSearchService = textSearchService;
            _specialFeatureSearchService = specialFeatureSearchService;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get
            {
                _loggingServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _loggingServiceProxy.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _loggingServiceProxy;
            }
        }

        /// <summary>
        /// Gets the text search service.
        /// </summary>
        /// <value>
        /// The text search service.
        /// </value>
        public ITextSearchServiceProxy TextSearchService
        {
            get
            {
                _textSearchService.SubSiteCode = Controller.SubSiteCode;
                _textSearchService.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _textSearchService;
            }
        }
        
        /// <summary>
        /// Gets the special feature search service.
        /// </summary>
        /// <value>
        /// The special feature search service.
        /// </value>
        public ISpecialFeatureSearchServiceProxy SpecialFeatureSearchService
        {
            get
            {
                _specialFeatureSearchService.SubSiteCode = Controller.SubSiteCode;
                _specialFeatureSearchService.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _specialFeatureSearchService;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Executes the search
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search response
        /// </returns>
        public SearchResponse ExecuteSearch(SearchRequest request)
        {
            var serviceRequest = CreateRequest(request);
            var response =  string.Equals(serviceRequest.SearchType, SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase) ? SpecialFeatureSearchService.Execute(serviceRequest) : TextSearchService.Execute(serviceRequest);
            LogSearch(serviceRequest.UserId);
            return CreateResponse(response, serviceRequest.SearchText, request.ShowSpecialFeature);
        }
        
        /// <summary>
        /// Creates the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search request.
        /// </returns>
        public Model.BusinessModel.SearchV2.SearchRequest CreateRequest(SearchRequest request)
        {
            var serviceRequest = new Model.BusinessModel.SearchV2.SearchRequest
            {
                UserId = Controller.UserId,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true,
                    PreventGrouping = true,
                    PreventDocumentLinks = true,
                    PreventAlternativePublications = true
                }
            };
            SetSearchLogging(serviceRequest, request);
            if (request != null)
            {
                serviceRequest.SearchType = !string.IsNullOrWhiteSpace(request.Sf) ? SearchType.ParliamentHistory : SearchType.Basic;
                serviceRequest.StartOffset = request.Start;
                serviceRequest.Rows = request.Rows;
                serviceRequest.SearchText = TextFormatter.RemoveUnsafeCharacters(request.Q);
                serviceRequest.Sort = string.IsNullOrWhiteSpace(request.Sort) ? TextSearchSortOrder.RelevanceDesc : request.Sort;
                serviceRequest.Filters.AddRange(request.Fq);
                if (!string.IsNullOrWhiteSpace(request.Sf) && !string.IsNullOrWhiteSpace(request.DocumentId))
                {
                    serviceRequest.SearchType = SearchType.ParliamentHistory;
                    serviceRequest.SpecialFeatureSearch = new SpecialFeatureSearch{SpecialFeatureName = request.Sf.Trim(), DocumentId = request.DocumentId.Trim()};
                }
            }
            return serviceRequest;
        }

        /// <summary>
        /// Creates the response.
        /// </summary>
        /// <param name="serviceResponse">The service response.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="includeSpecialFeatures">if set to <c>true</c> include special features.</param>
        /// <returns>
        /// Returns Search response
        /// </returns>
        public SearchResponse CreateResponse(Model.BusinessModel.SearchV2.SearchResponse serviceResponse, string searchText, bool includeSpecialFeatures)
        {
            var response = new SearchResponse();
            if (serviceResponse != null)
            {
                response.Count = serviceResponse.Count;
                if (serviceResponse.Documents != null && serviceResponse.Documents.Count > 0)
                {
                    response.Documents = new List<Document>();
                    var autoLogOnToken = GetAutoLogOnToken(Controller.UserId);
                    var documentIndex = 0;
                    foreach (var document in serviceResponse.Documents)
                    {
                        documentIndex++;
                        var mappedDocument = Mapper.Map<Model.BusinessModel.SearchV2.Document, Document>(document);
                        mappedDocument.Url = GetDocumentUrl(documentIndex, document.Url, searchText);
                        if (!string.IsNullOrWhiteSpace(mappedDocument.Url) && !string.IsNullOrWhiteSpace(autoLogOnToken))
                        {
                            mappedDocument.UrlWithAutoLogOnToken = string.Concat(mappedDocument.Url, "&", autoLogOnToken);
                        }
                        if (mappedDocument.LawArea != null && mappedDocument.LawArea.Count == 0)
                        {
                            mappedDocument.LawArea = null;
                        }
                        if (mappedDocument.Sources != null && mappedDocument.Sources.Count == 0)
                        {
                            mappedDocument.Sources = null;
                        }
                        response.Documents.Add(mappedDocument);
                    }
                    SetSpecialFeatures(includeSpecialFeatures, serviceResponse, response);
                }
                if (serviceResponse.NavigationGroups != null && serviceResponse.NavigationGroups.Count > 0)
                {
                    response.NavigationGroups = GetNavigation(serviceResponse.NavigationGroups, Controller.CultureCode);
                }
                if (serviceResponse.AlertDetail != null)
                {
                    response.AlertMetadata.Name = serviceResponse.AlertDetail.Name;
                    response.AlertMetadata.SearchType = GetResourceTextForSearchType(serviceResponse.AlertDetail.SearchType, Controller.CultureCode);
                    response.AlertMetadata.EmailSentOn = serviceResponse.AlertDetail.AlertSent.HasValue ? DateTimeHelper.GetUniversalTime(serviceResponse.AlertDetail.AlertSent.Value) : string.Empty;
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the type of the resource text for search.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// search type text resource
        /// </returns>
        public static string GetResourceTextForSearchType(string searchType, string uiCultureCode)
        {
            string validResourceSearchType;
            switch (searchType)
            {
                case SearchType.Basic:
                    validResourceSearchType = TextResourceManager.GetResource(TextResourceKeys.SearchTypeBasicSearch, uiCultureCode);
                    break;
                case SearchType.ParliamentHistory:
                    validResourceSearchType = TextResourceManager.GetResource(TextResourceKeys.References, uiCultureCode);
                    break;
                case SearchType.Comprehensive:
                    validResourceSearchType = TextResourceManager.GetResource(TextResourceKeys.SearchTypeComprehensiveSearch, uiCultureCode);
                    break;
                case SearchType.Dossier:
                    validResourceSearchType = TextResourceManager.GetResource(TextResourceKeys.Dossier, uiCultureCode);
                    break;
                case SearchType.DocumentBrowserWithBron:
                    validResourceSearchType = TextResourceManager.GetResource(TextResourceKeys.SearchTypeDocumentBrowserWithBron, uiCultureCode);
                    break;
                case SearchType.CurrentContent:
                    validResourceSearchType = TextResourceManager.GetResource(TextResourceKeys.RecentlyAppeared, uiCultureCode);
                    break;
                default:
                    validResourceSearchType = searchType;
                    break;
            }
            return validResourceSearchType;
        }

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="navigationResponse">The navigation response.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns navigation in API response format
        /// </returns>
        private static ICollection<NavigationGroup> GetNavigation(IEnumerable<Model.BusinessModel.Search.Navigation.NavigationGroup> navigationResponse, string uiCultureCode)
        {
            var navigationLabels = GetNavigationLabels(uiCultureCode);
            var groups = new Collection<NavigationGroup>();
            foreach (var navigationGroup in navigationResponse)
            {
                var group = new NavigationGroup
                {
                    Text = !string.IsNullOrWhiteSpace(navigationGroup.DisplayText) ? navigationGroup.DisplayText : GetNavigationGroupText(navigationGroup.Field, navigationLabels),
                    Navigations = new List<NavigationItem>()
                };
                if (navigationGroup.NavigationItems != null && navigationGroup.NavigationItems.Count > 0)
                {
                    foreach (var item in navigationGroup.NavigationItems)
                    {
                        var navigationItem = new NavigationItem
                        {
                            Text = item.DisplayText,
                            Count = item.Count,
                            Filter = navigationGroup.Field + NavigationSeparator.FieldValueSeparator + item.Value
                        };
                        group.Navigations.Add(navigationItem);
                    }
                }
                groups.Add(group);
            }
            return groups;
        }

        /// <summary>
        /// Logs the search.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void LogSearch(int userId)
        {
            var logRequest = new AppUsageLogRequest { EventId = EventType.ApiExecuteSearch, ChangesMade = Controller.Request.RequestUri.Query, UserId = userId };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Gets the navigation group text.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="navigationLabels">The navigation labels.</param>
        /// <returns>
        /// Returns navigation group text
        /// </returns>
        private static string GetNavigationGroupText(string field, ICollection<KeyValuePair<string, string>> navigationLabels)
        {
            var label = navigationLabels.Where(x => string.Equals(field, x.Key, StringComparison.OrdinalIgnoreCase)).Select(x => x.Value).FirstOrDefault();
            return string.IsNullOrWhiteSpace(label) ? field : label;
        }

        /// <summary>
        /// Gets the navigation labels.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns collection
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static ICollection<KeyValuePair<string, string>> GetNavigationLabels(string uiCultureCode)
        {
            return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(SearchIndex.SourceHf, TextResourceManager.GetResource(TextResourceKeys.Source, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.SourceHfDutchBelgium, TextResourceManager.GetResource(TextResourceKeys.Source, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.SourceHfFrenchBelgium, TextResourceManager.GetResource(TextResourceKeys.Source, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.JurisdictionHf, TextResourceManager.GetResource(TextResourceKeys.Type, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.JurisdictionHfDutchBelgium, TextResourceManager.GetResource(TextResourceKeys.Type, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.JurisdictionHfFrenchBelgium, TextResourceManager.GetResource(TextResourceKeys.Type, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.IssuingInstitutionHf, TextResourceManager.GetResource(TextResourceKeys.Institution, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.IssuingInstitutionHfDutchBelgium, TextResourceManager.GetResource(TextResourceKeys.Institution, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.IssuingInstitutionHfFrenchBelgium, TextResourceManager.GetResource(TextResourceKeys.Institution, uiCultureCode)),
                new KeyValuePair<string, string>(CustomNavigations.PublicationYearGroup, TextResourceManager.GetResource(TextResourceKeys.SearchNavigationGroupPublicationYear, uiCultureCode)),
                new KeyValuePair<string, string>(CustomNavigations.PublicationDateYear, TextResourceManager.GetResource(TextResourceKeys.SearchNavigationGroupPublicationYear, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.Topic, TextResourceManager.GetResource(TextResourceKeys.SearchNavigationGroupTopic, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.TopicDutchBelgium, TextResourceManager.GetResource(TextResourceKeys.SearchNavigationGroupTopic, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.TopicFrenchBelgium, TextResourceManager.GetResource(TextResourceKeys.SearchNavigationGroupTopic, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.Status, TextResourceManager.GetResource(TextResourceKeys.Status, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.StatusDutchBelgium, TextResourceManager.GetResource(TextResourceKeys.Status, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.StatusFrenchBelgium, TextResourceManager.GetResource(TextResourceKeys.Status, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.CategoriesHf, TextResourceManager.GetResource(TextResourceKeys.Category, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.CategoriesHfDutchBelgium, TextResourceManager.GetResource(TextResourceKeys.Category, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.CategoriesHfFrenchBelgium, TextResourceManager.GetResource(TextResourceKeys.Category, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.LawArea, TextResourceManager.GetResource(TextResourceKeys.LawArea, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.LawAreaDutchBelgium, TextResourceManager.GetResource(TextResourceKeys.LawArea, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.LawAreaFrenchBelgium, TextResourceManager.GetResource(TextResourceKeys.LawArea, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.Annotated, TextResourceManager.GetResource(TextResourceKeys.Annotated, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.Authors, TextResourceManager.GetResource(TextResourceKeys.Author, uiCultureCode)),
                new KeyValuePair<string, string>(SearchIndex.Publisher, TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode))
            };
        }

        /// <summary>
        /// Sets the search logging.
        /// </summary>
        /// <param name="serviceRequest">The service request.</param>
        /// <param name="request">The request.</param>
        private static void SetSearchLogging(Model.BusinessModel.SearchV2.SearchRequest serviceRequest, SearchRequest request)
        {
            serviceRequest.SearchLogging = new SearchLogging { ApplicationName = Application.Api, SearchAction = SearchAction.Search };
            if (request.Fq?.Count > 0)
            {
                serviceRequest.SearchLogging.SearchAction = SearchAction.SimpleNavigation;
            }
        }

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="documentIndex">Index of the document.</param>
        /// <param name="url">The URL.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns document URL
        /// </returns>
        private static string GetDocumentUrl(int documentIndex, string url, string searchText)
        {
            var documentUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(url))
            {
                var webSiteBaseAddressWithApiApplicationUrl = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, url, "{0}", "app=" + Application.Api, string.Concat("&docindex=", documentIndex), string.Concat("&stext=", searchText.ToUrlEncode()));
                documentUrl = string.Format(CultureInfo.InvariantCulture, webSiteBaseAddressWithApiApplicationUrl, url.IndexOf("?", StringComparison.OrdinalIgnoreCase) != -1 ? "&" : "?");
            }
            return documentUrl;
        }

        /// <summary>
        /// Gets the automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the auto log on token
        /// </returns>
        private static string GetAutoLogOnToken(int userId)
        {
            if (userId > 0)
            {
                var autoLogOnToken = new AutoLogOnToken
                {
                    UserId = userId,
                    ExpiredOn = DateTime.Now.AddMinutes(ConfigurationParameter.AutoLogOnTimeoutForDocumentOpenRequest)
                };
                return "alt=" + WebUtility.UrlEncode(AutoLogOnTokenGenerator.GetToken(autoLogOnToken));
            }
            return string.Empty;
        }

        /// <summary>
        /// Sets the special features.
        /// </summary>
        /// <param name="includeSpecialFeatures">if set to <c>true</c> include special features.</param>
        /// <param name="serviceResponse">The service response.</param>
        /// <param name="response">The response.</param>
        private void SetSpecialFeatures(bool includeSpecialFeatures, Model.BusinessModel.SearchV2.SearchResponse serviceResponse, SearchResponse response)
        {
            if (includeSpecialFeatures && serviceResponse != null && serviceResponse.Documents.Any() && response != null)
            {
                var specialFeatureOptionRequest = new SpecialFeatureOptionRequest {ShowOnlySearchableSpecialFeature = true, UserId = Controller.UserId};
                specialFeatureOptionRequest.DocumentIds.AddRange(serviceResponse.Documents.Select(x => x.Id).ToArray());
                var specialFeaturesResponse = SpecialFeatureSearchService.GetSpecialFeatures(specialFeatureOptionRequest);
                if(specialFeaturesResponse != null && specialFeaturesResponse.Any())
                {
                    foreach (var specialFeatureDocumentInformation in specialFeaturesResponse.Where(x => x.SpecialFeatures.Any()))
                    {
                        var document = response.Documents.FirstOrDefault(x => string.Equals(x.Id, specialFeatureDocumentInformation.DocumentId, StringComparison.OrdinalIgnoreCase));
                        if (document != null)
                        {
                            var specialFeatures = Mapper.Map<ICollection<Model.BusinessModel.Documents.SpecialFeatureLink>, ICollection<SpecialFeatureLink>>(specialFeatureDocumentInformation.SpecialFeatures);
                            if (specialFeatures != null && specialFeatures.Any())
                            {
                                document.SpecialFeatures = specialFeatures;
                            }
                        }
                    }
                }
            }
        }

        #endregion
    }
}