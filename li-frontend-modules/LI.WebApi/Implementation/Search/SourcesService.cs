using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Logging;
using LI.Resources.Localization;
using LI.ServiceProxy;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Search;
using LI.WebApi.Core.Security;
using LI.WebApi.Models.Version1.Search.Navigation;
using LI.WebApi.Models.Version1.Search.Source;
using System;
using System.Globalization;
using System.Linq;
using BusinessModel = LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.WebApi.Implementation.Search
{
    /// <summary>
    /// Sources service class
    /// </summary>
    public class SourcesService : ImplementationBase, ISourcesService
    {
        #region Member variables

        /// <summary>
        /// The source service proxy
        /// </summary>
        private readonly ISourceServiceProxy _sourceServiceProxy;

        /// <summary>
        /// The logging service
        /// </summary>
        private readonly ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourcesService" /> class.
        /// </summary>
        /// <param name="sourceServiceProxy">The source service proxy.</param>
        /// <param name="loggingServiceProxy">The logging service proxy.</param>
        public SourcesService(ISourceServiceProxy sourceServiceProxy, ILoggingServiceProxy loggingServiceProxy)
        {
            _sourceServiceProxy = sourceServiceProxy;
            _loggingServiceProxy = loggingServiceProxy;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the source service proxy.
        /// </summary>
        /// <value>
        /// The source service proxy.
        /// </value>
        public ISourceServiceProxy SourceProxy
        {
            get
            {
                _sourceServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _sourceServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _sourceServiceProxy;
            }
        }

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
                _loggingServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _loggingServiceProxy;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source list response
        /// </returns>
        public SourceListResponse GetSources(SourceListRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.Q))
            {
                request.Q = TextFormatter.RemoveUnsafeCharacters(request.Q);
            }
            var serviceRequest = request != null ? Mapper.Map<SourceListRequest, BusinessModel.SourceListRequest>(request) : new BusinessModel.SourceListRequest();
            serviceRequest.UserId = Controller.UserId;
            serviceRequest.ApplicationName = Application.Api;
            var response = SourceProxy.PerformSearch(serviceRequest);
            TuneCatalogSources(response);
            var result = Mapper.Map<BusinessModel.SourceListResponse, SourceListResponse>(response);
            SetNavigationFilter(result, Controller.CultureCode);
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.ApiGetSources,
                ChangesMade = Controller.Request.RequestUri.Query,
                UserId = serviceRequest.UserId
            };
            LoggingService.LogAppUsageEvent(logRequest);
            return result;
        }

        /// <summary>
        /// Tunes the catalog sources.
        /// </summary>
        /// <param name="response">The response.</param>
        private static void TuneCatalogSources(BusinessModel.SourceListResponse response)
        {
            if (response != null && response.Count > 0 && response.Sources.HasItem())
            {
                response.Sources.Where(x => string.Equals(ResultDocumentType.Catalog, x.ResultDocumentType, StringComparison.OrdinalIgnoreCase)).Each(x => x.DisplayCode = x.DocumentId);
            }
        }

        /// <summary>
        /// Gets the source detail.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns source detail
        /// </returns>
        public SourcePreviewResponse GetSource(string source)
        {
            source = TextFormatter.RemoveUnsafeCharacters(source);
            var request = new BusinessModel.SourcePreviewRequest { DisplayCode = source, UserId = Controller.UserId };
            var response = SourceProxy.GetPreview(request);
            return Mapper.Map<BusinessModel.SourcePreviewResponse, SourcePreviewResponse>(response);
        }

        /// <summary>
        /// Sets the navigation filter.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetNavigationFilter(SourceListResponse result, string uiCultureCode)
        {
            if (result?.NavigationGroups == null) return;
            foreach (var group in result.NavigationGroups)
            {
                SetNavigationGroupText(@group, uiCultureCode);
                foreach (var navigation in @group.Navigations)
                {
                    navigation.Filter = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", @group.Field, navigation.Filter);
                }
            }
        }

        /// <summary>
        /// Sets the navigation group text.
        /// </summary>
        /// <param name="group">The group.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetNavigationGroupText(NavigationGroup group, string uiCultureCode)
        {
            switch (group.Field)
            {
                case LI.Core.Solr.Field.SearchIndex.SourceHf:
                case LI.Core.Solr.Field.SearchIndex.SourceHfDutchBelgium:
                case LI.Core.Solr.Field.SearchIndex.SourceHfFrenchBelgium:
                    group.Text = TextResourceManager.GetResource(TextResourceKeys.Source, uiCultureCode);
                    break;
                case LI.Core.Solr.Field.SearchIndex.LawArea:
                case LI.Core.Solr.Field.SearchIndex.LawAreaDutchBelgium:
                case LI.Core.Solr.Field.SearchIndex.LawAreaFrenchBelgium:
                    group.Text = TextResourceManager.GetResource(TextResourceKeys.LawArea, uiCultureCode);
                    break;
                case LI.Core.Solr.Field.SearchIndex.Publisher:
                    group.Text = TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode);
                    break;
                case LI.Core.Solr.Field.SearchIndex.Series:
                    group.Text = TextResourceManager.GetResource(TextResourceKeys.Series, uiCultureCode);
                    break;
            }
        }

        #endregion
    }
}