using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Personal homepage helper class
    /// </summary>
    public static class PersonalHomepageHelper
    {
        #region Member variables

        /// <summary>
        /// The source service proxy
        /// </summary>
        private static ISourceServiceProxy _sourceService;
        
        /// <summary>
        /// The law area service proxy
        /// </summary>
        private static ILawAreaServiceProxy _lawAreaServiceProxy;

        /// <summary>
        /// The source type service proxy
        /// </summary>
        private static ISourceTypeServiceProxy _sourceTypeServiceProxy;

        /// <summary>
        /// The publisher service proxy
        /// </summary>
        private static IPublisherServiceProxy _publisherServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the source service.
        /// </summary>
        /// <value>
        /// The source service.
        /// </value>
        public static ISourceServiceProxy SourceService
        {
            get
            {
                return _sourceService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ISourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()});
            }
            set { _sourceService = value; }
        }
        
        /// <summary>
        /// Gets or sets the law area service.
        /// </summary>
        /// <value>
        /// The law area service.
        /// </value>
        public static ILawAreaServiceProxy LawAreaService
        {
            get
            {
                return _lawAreaServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ILawAreaServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()});
            }
            set { _lawAreaServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the source type service.
        /// </summary>
        /// <value>
        /// The source type service.
        /// </value>
        public static ISourceTypeServiceProxy SourceTypeService
        {
            get
            {
                return _sourceTypeServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ISourceTypeServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()});
            }
            set { _sourceTypeServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the publisher service.
        /// </summary>
        /// <value>
        /// The publisher service.
        /// </value>
        public static IPublisherServiceProxy PublisherService
        {
            get
            {
                return _publisherServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IPublisherServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()});
            }
            set { _publisherServiceProxy = value; }
        }

        #endregion

        #region Method

        /// <summary>
        /// Gets the maximum limit reached view.
        /// </summary>
        /// <param name="pageType">Type of the page.</param>
        /// <returns>
        /// Returns Maximum limit reach on personal homepage view model
        /// </returns>
        public static MaxLimitReachOnPersonalHomepageViewModel GetMaximumLimitReachedViewModel(string pageType)
        {
            var model = new MaxLimitReachOnPersonalHomepageViewModel
            {
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.HomepageMaximumLimitReachedMessage
                },
                WidgetType = pageType,
                SubMessage = TextResources.HomepageMaximumLimitReachedSubMessage
            };
            return model;
        }

        /// <summary>
        /// Gets the source data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns Add source on personal homepage view model
        /// </returns>
        public static AddSourceOnPersonalHomepageViewModel GetSourceData(SourceDataRequest request, string uiCultureCode)
        {
            var model = new AddSourceOnPersonalHomepageViewModel();
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                model.SearchText = request.SearchText;
                model.IsAllowSearchText = true;
            }
            else
            {
                model.IsAllowSearchText = false;
            }
            var sourceResponse = GetSourceGroups(request, model, uiCultureCode);
            sourceResponse.DisplayMode = GetDisplayMode(request.DisplayMode);
            return sourceResponse;
        }

        /// <summary>
        /// Gets the selected source data by search text.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns Add source on personal homepage view model
        /// </returns>
        public static AddSourceOnPersonalHomepageViewModel GetSelectedSourceDataBySearchText(SourceDataRequest request, string uiCultureCode)
        {
            var sourceResponse = GetSourceData(request, uiCultureCode);
            if (sourceResponse != null && (sourceResponse.Navigation.Count > 0 || sourceResponse.Sources.Count > 0))
            {
                sourceResponse.SearchText = request.SearchText;
                sourceResponse.IsAllowSearchText = true;
            }
            else
            {
                sourceResponse = new AddSourceOnPersonalHomepageViewModel
                {
                    SearchText = request.SearchText,
                    IsAllowSearchText = true,
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Error,
                        Message = TextResources.HomepageNoSourceFoundMessage
                    }
                };
            }
            return sourceResponse;
        }

        /// <summary>
        /// Gets the selected source type data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns Add source on personal homepage view model
        /// </returns>
        public static AddSourceOnPersonalHomepageViewModel GetSelectedSourceTypeData(SourceDataRequest request, string uiCultureCode)
        {
            AddSourceOnPersonalHomepageViewModel model;
            if (string.IsNullOrWhiteSpace(request.DisplayMode))
            {
                model = new AddSourceOnPersonalHomepageViewModel { SearchText = TextResources.Search };
            }
            else
            {
                var sourceResponse = GetSourceData(request, uiCultureCode);
                if (sourceResponse != null && (sourceResponse.Navigation.Count > 0 || sourceResponse.Sources.Count > 0))
                {
                    model = sourceResponse;
                }
                else
                {
                    sourceResponse = new AddSourceOnPersonalHomepageViewModel
                    {
                        IsAllowSearchText = true,
                        FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.HomepageNoSourceFoundMessage
                        }
                    };
                    model = sourceResponse;
                }
            }
            return model;
        }

        /// <summary>
        /// Gets the maximum pinned limit reached view model.
        /// </summary>
        /// <param name="pageType">Type of the page.</param>
        /// <returns>Returns model which has maximum limit reach information.</returns>
        public static MaxLimitReachOnPersonalHomepageViewModel GetMaximumPinnedLimitReachedViewModel(string pageType)
        {
            var model = new MaxLimitReachOnPersonalHomepageViewModel
            {
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.HomepageMaximumLimitReachedMessage
                },
                WidgetType = pageType,
                SubMessage = TextResources.HomepageMaximumPinnedLimitReachedSubMessage
            };
            return model;
        }

        /// <summary>
        /// Loads the reference books.
        /// </summary>
        /// <returns>
        /// Returns reference books
        /// </returns>
        private static List<SourceItem> LoadReferenceBooks(SourceDataRequest request)
        {
            List<SourceItem> sources = null;
            var sourceRequest = GetSourceRequest(request);
            var response = SourceService.GetReferenceBooks(sourceRequest);
            if (response != null)
            {
                sources = response.Sources.Where(source => source.Id > 0).ToList();
            }
            return sources;
        }

        /// <summary>
        /// Loads the selected sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sources
        /// </returns>
        private static List<SourceItem> LoadSelectedSources(SourceDataRequest request)
        {
            List<SourceItem> sources = null;
            var sourceRequest = GetSourceRequest(request);
            var response = SourceService.GetSources(sourceRequest);
            if (response != null)
            {
                sources = response.Sources.Where(source => source.Id > 0).ToList();
            }
            return sources;
        }

        /// <summary>
        /// gets the source groups.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="model">The model.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns Source groups in view model
        /// </returns>
        private static AddSourceOnPersonalHomepageViewModel GetSourceGroups(SourceDataRequest request, AddSourceOnPersonalHomepageViewModel model, string uiCultureCode)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                model.Sources.AddRange(LoadSelectedSources(request));
            }
            else
            {
                if (string.IsNullOrWhiteSpace(request.GroupNavigationFilter))
                {
                    var sourceCategoryRequest = GetSourceCategoryRequest(request.CallFrom, request.CompanyId, request.SiteId);
                    if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.OnlyLawArea, StringComparison.OrdinalIgnoreCase))
                    {
                        model.Navigation.AddRange(GetNavigationGroups(LawAreaService.GetLawAreas(sourceCategoryRequest)));
                    }
                    else if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.OnlyPubType, StringComparison.OrdinalIgnoreCase))
                    {
                        model.Navigation.AddRange(GetNavigationGroups(SourceTypeService.GetSourceTypes(sourceCategoryRequest)));
                    }
                    else if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.OnlyPublisher, StringComparison.OrdinalIgnoreCase))
                    {
                        model.Navigation.AddRange(GetNavigationGroups(PublisherService.GetPublishers(sourceCategoryRequest)));
                    }
                    else if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.Naslagwerken, StringComparison.OrdinalIgnoreCase))
                    {
                        model.Sources.AddRange(LoadReferenceBooks(request));
                    }
                }
                else
                {
                    request.GroupNavigationFilter = GetFilterString(request.DisplayMode, uiCultureCode) + ":" + request.GroupNavigationFilter;
                    model.Sources.AddRange(LoadSelectedSources(request));
                }
            }
            return model;
        }

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns navigation groups
        /// </returns>
        private static List<NavigationItem> GetNavigationGroups(SourceCategoryResponse response)
        {
            List<NavigationItem> navigationItems = null;
            if (response != null)
            {
                navigationItems = response.Navigation as List<NavigationItem>;
            }
            return navigationItems;
        }

        /// <summary>
        /// Gets the display mode.
        /// </summary>
        /// <param name="displayMode">The display mode.</param>
        /// <returns>
        /// Returns display mode
        /// </returns>
        private static string GetDisplayMode(string displayMode)
        {
            var sourceDisplayMode = string.Empty;
            if (!string.IsNullOrWhiteSpace(displayMode))
            {
                if (string.Equals(displayMode, SourceSelectionDisplayMode.OnlyPubType, StringComparison.OrdinalIgnoreCase))
                {
                    sourceDisplayMode = SourceSelectionDisplayMode.PubType;
                }
                else if (string.Equals(displayMode, SourceSelectionDisplayMode.OnlyLawArea, StringComparison.OrdinalIgnoreCase))
                {
                    sourceDisplayMode = SourceSelectionDisplayMode.LawArea;
                }
                else if (string.Equals(displayMode, SourceSelectionDisplayMode.OnlyPublisher, StringComparison.OrdinalIgnoreCase))
                {
                    sourceDisplayMode = SourceSelectionDisplayMode.Publisher;
                }
                else if (string.Equals(displayMode, SourceSelectionDisplayMode.Naslagwerken, StringComparison.OrdinalIgnoreCase))
                {
                    sourceDisplayMode = SourceSelectionDisplayMode.Naslagwerken;
                }
            }
            return sourceDisplayMode;
        }

        /// <summary>
        /// Gets the source category request.
        /// </summary>
        /// <param name="callFrom">The call from.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns Source category request object
        /// </returns>
        private static SourceCategoryRequest GetSourceCategoryRequest(string callFrom, int? companyId, int? siteId)
        {
            var sourceCategoryRequest = new SourceCategoryRequest { UserId = SessionManager.UserId ?? 0 };
            if (!string.IsNullOrWhiteSpace(callFrom) && callFrom.Equals(CommonConstants.HomepageTemplate))
            {
                sourceCategoryRequest.CompanyId = companyId ?? 0;
                sourceCategoryRequest.IsCompanyAccessRequested = true;
                sourceCategoryRequest.SubSiteId = siteId;
            }
            return sourceCategoryRequest;
        }

        /// <summary>
        /// Gets the source request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source request object
        /// </returns>
        private static LI.Model.BusinessModel.Search.SourceSearch.SourceRequest GetSourceRequest(SourceDataRequest request)
        {
            var sourceRequest = new LI.Model.BusinessModel.Search.SourceSearch.SourceRequest { UserId = SessionManager.UserId ?? 0, SearchText = request.SearchText, SetLanguageFilter = true};
            if (!string.IsNullOrWhiteSpace(request.GroupNavigationFilter))
            {
                sourceRequest.NavigationFilters.Add(request.GroupNavigationFilter);
            }
            if (!string.IsNullOrWhiteSpace(request.CallFrom) && request.CallFrom.Equals(CommonConstants.HomepageTemplate))
            {
                sourceRequest.CompanyId = request.CompanyId;
                sourceRequest.IsCompanyAccessRequested = true;
                sourceRequest.SubSiteId = request.SiteId;
            }
            return sourceRequest;
        }

        /// <summary>
        /// Gets the filter string.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns filter string
        /// </returns>
        private static string GetFilterString(string filter, string uiCultureCode)
        {
            var filterValue = filter;
            if (string.Equals(filter, SourceSelectionDisplayMode.LawArea, StringComparison.OrdinalIgnoreCase))
            {
                filterValue = LanguageField.GetLawAreaField(uiCultureCode);
            }
            else if (string.Equals(filter, SourceSelectionDisplayMode.PubType, StringComparison.OrdinalIgnoreCase))
            {
                filterValue = LanguageField.GetSourceHfField(uiCultureCode);
            }
            else if (string.Equals(filter, SourceSelectionDisplayMode.Publisher, StringComparison.OrdinalIgnoreCase))
            {
                filterValue = SearchIndex.Publisher;
            }
            return filterValue;
        }

        #endregion
    }
}