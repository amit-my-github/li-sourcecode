using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier note status updater class.
    /// </summary>
    public class DossierNoteStatusUpdater : BusinessBase, IDossierNoteStatusUpdater
    {
        #region Member variables

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The batch count
        /// </summary>
        private const int BatchCount = 50;

        #endregion

        #region Constructor & Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierNoteStatusUpdater" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public DossierNoteStatusUpdater(string subSiteCode, IDossierNoteRepository dossierNoteRepository, ISolrSearcher solrSearcher)
        {
            _dossierNoteRepository = dossierNoteRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates status of pending notes of the given specified user identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void Update(long dossierId)
        {
            if (dossierId > 0)
            {
                _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var pendingDossierNotes = _dossierNoteRepository.GetDossierPendingNotes(dossierId);
                if (pendingDossierNotes != null && pendingDossierNotes.Tables[0].Rows.Count > 0)
                {
                    var noteIds = new List<string>();
                    foreach (DataRow dataRow in pendingDossierNotes.Tables[0].Rows)
                    {
                        noteIds.Add(dataRow.Field<string>("UUID"));
                        if (noteIds.Count % BatchCount == 0)
                        {
                            UpdateNoteStatus(noteIds);
                            noteIds.Clear();
                        }
                    }
                    if (noteIds.Count > 0)
                    {
                        UpdateNoteStatus(noteIds);
                    }
                }
            }
        }

        /// <summary>
        /// Updates the note status.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// Returns dossier note data
        public ICollection<DossierNote> UpdateNoteStatus(ICollection<string> noteIds)
        {
            _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierNotes = new List<DossierNote>();
            var response = GetDossierNoteFromSolr(noteIds);
            if (response != null && response.Count > 0)
            {
                dossierNotes.AddRange(response.Select(document => new DossierNote
                {
                    Uuid = Regex.Match(document.GetValue<string>(SearchIndex.Url), "=[a-zA-Z0-9/-]+", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)).Value.Substring(1),
                    DocumentID = document.GetValue<string>(SearchIndex.Id)
                }));
                _dossierNoteRepository.UpdateDocumentId(dossierNotes);
            }
            return dossierNotes;
        }

        /// <summary>
        /// Gets the dossier note from solr.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns processed notes from solr.
        /// </returns>
        private ICollection<SolrDocument> GetDossierNoteFromSolr(ICollection<string> noteIds)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var noteUrls = noteIds.Select(noteId => DocumentUtility.GetDossierNoteUrl(noteId, SubSiteCode)).ToList();
            var queryBuilder = new QueryBuilder(new SolrMultipleValueFieldQuery(SearchIndex.Url, noteUrls) { Operator = QueryOperator.Or })
            {
                Start = 0,
                Rows = noteIds.Count,
                Fields = new[] { SearchIndex.Url, SearchIndex.Id }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result != null && result.Documents != null && result.Documents.Count > 0 ? result.Documents : new List<SolrDocument>();
        }

        #endregion
    }
}