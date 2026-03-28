using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Awareness box manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAwarenessBoxManager" />
    public class AwarenessBoxManager : BusinessBase, IAwarenessBoxManager
    {
        #region Member variables

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessBoxManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public AwarenessBoxManager(string subSiteCode, ISolrIndexer solrIndexer)
        {
            _solrIndexer = solrIndexer;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Commits the awareness box result.
        /// </summary>
        public void Commit()
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            _solrIndexer.Commit(solrConfiguration);
        }

        /// <summary>
        /// Removes the duplicate.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="resultDocuments">The result documents.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns final list of documents after removing duplicate documents.
        /// </returns>
        public ICollection<Model.BusinessModel.SearchV2.Document> RemoveDuplicate(int alertId, ICollection<Model.BusinessModel.SearchV2.Document> resultDocuments, ICollection<string> documentIds)
        {
            var finalResultDocuments = new List<Model.BusinessModel.SearchV2.Document>();
            if (documentIds != null && documentIds.Count > 0)
            {
                finalResultDocuments = resultDocuments.ToList();
                foreach (var documentId in documentIds)
                {
                    var foundDocument = finalResultDocuments.Where(x => x.Id == documentId).Select(x => x).FirstOrDefault();
                    if (foundDocument != null)
                    {
                        finalResultDocuments.Remove(foundDocument);
                    }
                }
            }
            return finalResultDocuments;
        }

        /// <summary>
        /// Updates the awareness box.
        /// </summary>
        /// <param name="request">The request.</param>
        public void UpdateAwarenessBox(AddAwarenessDocumentRequest request)
        {
            if (request != null && request.AlertId > 0 && request.UserId > 0 && request.Documents.Count > 0)
            {
                var postBunchSize = ConfigurationParameter.AwarenessBoxIndexingBunchSize;
                var bunchCounter = 0;
                var solrDocuments = new List<SolrDocument>();
                var configuration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                foreach (var document in request.Documents)
                {
                    if (bunchCounter == postBunchSize)
                    {
                        _solrIndexer.Add(configuration, solrDocuments);
                        solrDocuments.Clear();
                        bunchCounter = 0;
                    }
                    var fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.AwarenessKey, string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", request.UserId.ToString(CultureInfo.InvariantCulture), request.AlertId.ToString(CultureInfo.InvariantCulture), document.Id)),
                        new DocumentField(AwarenessBoxIndex.Id, Guid.NewGuid().ToString()),
                        new DocumentField(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                        new DocumentField(AwarenessBoxIndex.UserId, request.UserId.ToString(CultureInfo.InvariantCulture)),
                        new DocumentField(AwarenessBoxIndex.AwarenessId, request.AlertId.ToString(CultureInfo.InvariantCulture)),
                        new DocumentField(AwarenessBoxIndex.DocumentId, document.Id),
                        new DocumentField(AwarenessBoxIndex.TimeChecked,  document.Timestamp ?? DateTime.Now)
                    };
                    if (!string.IsNullOrWhiteSpace(request.ViewId))
                    {
                        fields.Add(new DocumentField(AwarenessBoxIndex.ViewId, request.ViewId));
                    }
                    if (!string.IsNullOrWhiteSpace(request.Source) && (string.Equals(request.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || (string.Equals(request.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase) && request.IsCollection)))
                    {
                        fields.Add(new DocumentField(AwarenessBoxIndex.Source, request.Source));
                    }
                    else if (string.Equals(request.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) && document.Sources.HasItem())
                    {
                        fields.Add(new DocumentField(AwarenessBoxIndex.Source, document.Sources.First()));
                    }
                    else if (string.Equals(request.SearchType, SearchType.Library, StringComparison.OrdinalIgnoreCase))
                    {
                        fields.Add(new DocumentField(AwarenessBoxIndex.Source, document.Sources.First()));
                    }
                    bunchCounter = bunchCounter + 1;
                    solrDocuments.Add(new SolrDocument { Fields = fields });
                }
                if (solrDocuments.HasItem())
                {
                    _solrIndexer.Add(configuration, solrDocuments);
                }
            }
        }
        
        #endregion
    }
}
