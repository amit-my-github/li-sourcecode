using AutoMapper;
using LI.AlertsSelector.Log;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Source;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Source;
using LI.Model.BusinessModel.SearchV2;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.AlertsSelector.Search
{
    /// <summary>
    /// Source search executor class
    /// </summary>
    /// <seealso cref="ISearchManager" />
    public class SourceSearchExecutor : ISearchManager
    {
        #region Member variables

        /// <summary>
        /// The awareness box manager
        /// </summary>
        private IAwarenessBoxManager _awarenessBoxManager;

        /// <summary>
        /// The logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The search executor
        /// </summary>
        private ISearchExecutor _searchExecutor;

        /// <summary>
        /// The source list provider
        /// </summary>
        private ISourceListProvider _sourceListProvider;

        /// <summary>
        /// The dossier collection handler
        /// </summary>
        private IDossierCollectionHandler _dossierCollectionHandler;

        #endregion

        #region Property
        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        public Model.BusinessModel.Awareness.Alert AlertInfo { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the search request.
        /// </summary>
        /// <value>
        /// The search request.
        /// </value>
        public SearchRequest SearchRequest { get; set; }

        /// <summary>
        /// Gets or sets the awareness box manager.
        /// </summary>
        /// <value>
        /// The awareness box manager.
        /// </value>
        public IAwarenessBoxManager AwarenessBoxManager
        {
            get { return _awarenessBoxManager ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAwarenessBoxManager>(); }
            set { _awarenessBoxManager = value; }
        }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the search executor.
        /// </summary>
        /// <value>
        /// The search executor.
        /// </value>
        public ISearchExecutor SearchExecutor
        {
            get { return _searchExecutor ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISearchExecutor>("TextSearchAlertExecutor"); }
            set { _searchExecutor = value; }
        }

        /// <summary>
        /// Gets or sets the source list provider.
        /// </summary>
        /// <value>
        /// The source list provider.
        /// </value>
        public ISourceListProvider SourceListProvider
        {
            get { return _sourceListProvider ?? (_sourceListProvider = ObjectFactory.GetInstance<ISourceListProvider>()); }
            set { _sourceListProvider = value; }
        }

        /// <summary>
        /// Gets or sets the dossier collection handler.
        /// </summary>
        /// <value>
        /// The dossier collection handler.
        /// </value>
        public IDossierCollectionHandler DossierCollectionHandler
        {
            get { return _dossierCollectionHandler ?? (_dossierCollectionHandler = ObjectFactory.GetInstance<IDossierCollectionHandler>()); }
            set { _dossierCollectionHandler = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Process specified alerts.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        public void Process()
        {
            SourceListProvider.SubSiteCode = SubSiteCode;
            DossierCollectionHandler.SubSiteCode = SubSiteCode;
            if (AlertInfo != null)
            {
                if (string.Equals(AlertInfo.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                {
                    ProcessCollection();
                }
                else
                {
                    ICollection<string> publicationIds = null;
                    if (string.Equals(AlertInfo.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
                    {
                        if (!string.IsNullOrWhiteSpace(AlertInfo.SearchInfo.PublicationId))
                        {
                            publicationIds = AlertInfo.SearchInfo.PublicationId.ToUniqueList(",") as List<string>;
                        }
                    }
                    else if (string.Equals(AlertInfo.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
                    {
                        publicationIds = AlertSourceSelectionParser.Parser(AlertInfo.SearchInfo.SourceSelectedNodes);
                    }
                    if (publicationIds?.Count > 0)
                    {
                        foreach (var publicationId in publicationIds)
                        {
                            try
                            {
                                if (string.IsNullOrWhiteSpace(publicationId) || string.Equals(publicationId, InternalSource.GroupId, StringComparison.OrdinalIgnoreCase)) continue;
                                int? id = null;
                                if (publicationId.Trim().IsNumeric())
                                {
                                    id = Convert.ToInt32(publicationId.Trim(), CultureInfo.InvariantCulture);
                                }
                                if (id.HasValue)
                                {
                                    ProcessSourceSearch(id.Value);
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.Error(new LogData { Message = ex.ToString(), AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserEmailAddress = AlertInfo.Email, TitleId = @"[TITLE ID]=" + publicationId });
                            }
                        }
                    }
                    else
                    {
                        Logger.Warning(new LogData { Message = @"Unable to process. [REASON]= Publication Id is not available in search info.", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserEmailAddress = AlertInfo.Email });
                    }
                }
            }
        }

        /// <summary>
        ///  process for source search.
        /// </summary>
        /// <param name="publicationId">The publication identifier.</param>
        private void ProcessSourceSearch(int publicationId)
        {
            if (string.Equals(AlertInfo.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
            {
                ProcessCurrentContent(publicationId);
            }
            else if (string.Equals(AlertInfo.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
            {
                ProcessSource(publicationId);
            }
        }

        /// <summary>
        /// Processes the collection.
        /// </summary>
        private void ProcessCollection()
        {
            var sources = DossierCollectionHandler.GetSources(AlertInfo.SearchInfo.DossierId);
            if (sources.HasItem())
            {
                foreach (var source in sources)
                {
                    var request = GetRequest();
                    request.Sources.Add(source);
                    var searchResult = PerformSearch(request);
                    UpdateAwarenessBox(searchResult.Documents, SubSiteCode, source, true);
                }
            }

            var hasCatalogDocument = DossierCollectionHandler.HasCatalogDocument(AlertInfo.SearchInfo.DossierId);
            if (hasCatalogDocument)
            {
                var request = GetRequest();
                var searchResult = PerformSearch(request);
                UpdateAwarenessBox(searchResult.Documents, SubSiteCode, null, true);
            }
        }

        /// <summary>
        /// Process current content for solr.
        /// </summary>
        /// <param name="publicationId">The publication identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        private void ProcessCurrentContent(int publicationId)
        {
            var publicationDisplayCodes = SourceListProvider.GetPublicationDisplayCodes(new List<int> { publicationId });
            if (publicationDisplayCodes != null && publicationDisplayCodes.Count > 0)
            {
                var source = publicationDisplayCodes.First();
                var request = GetRequest();
                request.Sources.Add(source);
                var searchResult = PerformSearch(request);
                UpdateAwarenessBox(searchResult.Documents, SubSiteCode, source, false);
            }
            else
            {
                Logger.Warning(new LogData { Message = @"Unable to process. [REASON]= Publication Id unavailable in database.", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserEmailAddress = AlertInfo.Email, TitleId = "[TITLE ID]=" + Convert.ToString(publicationId, CultureInfo.InvariantCulture) });
            }
        }

        /// <summary>
        /// Process source search for solr.
        /// </summary>
        /// <param name="publicationId">The publication identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        private void ProcessSource(int publicationId)
        {
            if (publicationId == InternalSource.Id) return;
            var publicationDisplayCodes = SourceListProvider.GetPublicationDisplayCodes(new List<int> { publicationId });
            if (publicationDisplayCodes != null && publicationDisplayCodes.Count > 0)
            {
                var source = publicationDisplayCodes.First();
                var request = GetRequest();
                request.Sources.Add(source);
                var searchResult = PerformSearch(request);
                UpdateAwarenessBox(searchResult.Documents, SubSiteCode, source, false);
            }
            else
            {
                Logger.Warning(new LogData { Message = @"Unable to process. [REASON]= Publication Id unavailable in database.", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserEmailAddress = AlertInfo.Email, TitleId = "[TITLE ID]=" + Convert.ToString(publicationId, CultureInfo.InvariantCulture) });
            }
        }

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <returns>Returns request.</returns>
        private SearchRequest GetRequest()
        {
            var request = Mapper.Map<SearchRequest, SearchRequest>(SearchRequest);
            request.Sources.Clear();
            return request;
        }

        /// <summary>
        /// Performs the search.
        /// </summary>
        /// <returns>
        /// Returns search results
        /// </returns>
        private SearchResponse PerformSearch(SearchRequest request)
        {
            return SearchExecutor.Execute(request);
        }

        /// <summary>
        /// Updates the awareness box.
        /// </summary>
        /// <param name="resultDocuments">The result documents.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="source">The source.</param>
        /// <param name="isCollection">if set to <c>true</c> [is collection].</param>
        private void UpdateAwarenessBox(ICollection<Document> resultDocuments, string subSiteCode, string source, bool isCollection)
        {
            AwarenessBoxManager.Update(AlertInfo, resultDocuments, source, subSiteCode, isCollection);
        }

        #endregion
    }
}
