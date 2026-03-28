using LI.AlertsSelector.Log;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SearchV2;
using StructureMap;
using System.Collections.Generic;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.AlertsSelector.Search
{
    /// <summary>
    /// Source Catalog Search Executor Class
    /// </summary>
    public class SourceCatalogSearchExecutor : ISearchManager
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
            get { return _searchExecutor ??  ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISearchExecutor>("SourceCatalogSearchExecutor"); }
            set { _searchExecutor = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Process specified alerts.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        public void Process()
        {
            var searchResult = PerformSearch();
            if (searchResult == null || !searchResult.Documents.HasItem())
            {
                Logger.Info(new LogData { Message = @"New document not found.", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserEmailAddress = AlertInfo.Email });
                return;
            }
            UpdateAwarenessBox(searchResult.Documents, SubSiteCode);
        }

        /// <summary>
        /// Performs the search.
        /// </summary>
        /// <returns>
        /// Returns search result
        /// </returns>
        private SearchResponse PerformSearch()
        {
            return SearchExecutor.Execute(SearchRequest);
        }
        
        /// <summary>
        /// Updates the awareness box.
        /// </summary>
        /// <param name="resultDocuments">The result documents.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        private void UpdateAwarenessBox(ICollection<Document> resultDocuments, string subSiteCode)
        {
            AwarenessBoxManager.Update(AlertInfo, resultDocuments, null, subSiteCode, false);
        }

        #endregion
    }
}