using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Dossier document provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDossierDocumentProvider" />
    public class DossierDocumentProvider : BusinessBase, IDossierDocumentProvider
    {

        #region Member variables
        
        /// <summary>
        /// The dossier document parser
        /// </summary>
        private readonly IDossierDocumentParser _dossierDocumentParser;

        /// <summary>
        /// The document searcher
        /// </summary>
        private readonly Search.Dossier.IDocumentSearcher _documentSearcher;

        /// <summary>
        /// The dossier pending document
        /// </summary>
        private readonly IDossierPendingDocument _dossierPendingDocument;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierDocumentProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierDocumentParser">The dossier document parser.</param>
        /// <param name="dossierPendingDocument">The dossier pending document.</param>
        /// <param name="documentSearcher">The document searcher.</param>
        public DossierDocumentProvider(string subSiteCode, IDossierDocumentParser dossierDocumentParser, IDossierPendingDocument dossierPendingDocument, Search.Dossier.IDocumentSearcher documentSearcher)
        {
            _dossierDocumentParser = dossierDocumentParser;
            _documentSearcher = documentSearcher;
            _dossierPendingDocument = dossierPendingDocument;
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
            _documentSearcher.SubSiteCode = subSiteCode;
            _dossierDocumentParser.SubSiteCode = subSiteCode;
            _dossierPendingDocument.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _documentSearcher.UiCultureCode = uiCultureCode;
            _dossierDocumentParser.UiCultureCode = uiCultureCode;
            _dossierPendingDocument.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the dossier documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        public void Process(EmailSearchResultRequest request, SearchResponse response)
        {
            ParseDossierDocuments(request, response);
            SetAttachedNotes(request, response);
            SetPendingNotes(request, response);
            ArrangeDossierNoteDocument(request, response);
        }

        /// <summary>
        /// Parses the dossier documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void ParseDossierDocuments(EmailSearchResultRequest request, SearchResponse response)
        {
            if (request.DossierId.HasValue && request.DossierId.Value > 0)
            {
                _dossierDocumentParser.ParseDossierDocuments(response.Documents, request.DossierId.Value);
            }
        }

        /// <summary>
        /// Processes the attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetAttachedNotes(EmailSearchResultRequest request, SearchResponse response)
        {
            if (request.DossierId.HasValue && request.DossierId.Value > 0 && response.Documents.HasItem())
            {
                var documentSearchRequest = new DossierDocumentSearchRequest
                {
                    UserId = request.UserId,
                    DossierId = request.DossierId.Value
                };
                documentSearchRequest.Documents.Clear();
                documentSearchRequest.Documents.AddRange(response.Documents);
                _documentSearcher.SetAttachedNotes(documentSearchRequest);
            }
        }

        /// <summary>
        /// Sets the pending notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetPendingNotes(EmailSearchResultRequest request, SearchResponse response)
        {
            if (request.DossierId.HasValue && request.DossierId.Value > 0)
            {
                var pendingNotes = request.SelectedDocuments.Where(s => string.Equals(s.SpecialDocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase) && s.IsPendingNote.HasValue && s.IsPendingNote.Value && !string.IsNullOrWhiteSpace(s.DocumentId)).Select(s => Convert.ToInt64(s.DocumentId, CultureInfo.InvariantCulture)).ToList();
                if (pendingNotes.HasItem())
                {
                    var pendingDocuments = _dossierPendingDocument.GetPendingDocuments(request.DossierId.Value, request.UserId, pendingNotes);
                    if (pendingDocuments.HasItem())
                    {
                        response.Documents.AddRange(pendingDocuments);
                    }
                }
            }
        }

        /// <summary>
        /// Arranges the dossier note document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private static void ArrangeDossierNoteDocument(EmailSearchResultRequest request, SearchResponse response)
        {
            if (request.DossierId.HasValue && request.DossierId.Value > 0 && request.SelectedDocuments.HasItem() && response.Documents.HasItem() && request.SelectedDocuments.Count == response.Documents.Count)
            {
                ArrangeDocuments(request, response);
            }
        }

        /// <summary>
        /// Arrange the documents based on the sequence of result when requested.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private static void ArrangeDocuments(EmailSearchResultRequest request, SearchResponse response)
        {
            var pendingDossierNoteDocumentsCount = request.SelectedDocuments.Count(s => !string.IsNullOrWhiteSpace(s.SpecialDocumentType) && string.Equals(s.SpecialDocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase) && s.IsPendingNote.HasValue && s.IsPendingNote.Value);
            if (pendingDossierNoteDocumentsCount > 0)
            {
                var requestedDocuments = request.SelectedDocuments.ToList();
                var responseDocuments = response.Documents.ToList();
                var normalDocumentsCount = request.SelectedDocuments.Count - pendingDossierNoteDocumentsCount;
                if (pendingDossierNoteDocumentsCount > normalDocumentsCount)
                {
                    ArrangeNormalDocuments(responseDocuments, requestedDocuments);
                }
                else
                {
                    ArrangePendingDocuments(responseDocuments, requestedDocuments);
                }
                response.Documents.Clear();
                response.Documents.AddRange(responseDocuments);
            }
        }

        /// <summary>
        /// Arrange the pending documents based on the sequence of result when requested.
        /// </summary>
        /// <param name="responseDocuments">The response documents.</param>
        /// <param name="requestedDocuments">The requested documents.</param>
        private static void ArrangePendingDocuments(List<Model.BusinessModel.SearchV2.Document> responseDocuments, List<EmailResultDocumentMetadata> requestedDocuments)
        {
            var pendingDossierNoteDocuments = responseDocuments.Where(s => s.DossierSearchInformation != null && s.DossierSearchInformation.IsPendingNote).ToList();
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
            foreach (var pendingNote in pendingDossierNoteDocuments)
            {
                var fromIndex = responseDocuments.FindIndex(x => x.DossierSearchInformation != null && x.DossierSearchInformation.NoteId == Convert.ToInt32(pendingNote.DossierSearchInformation.NoteId, CultureInfo.InvariantCulture));
                var toIndex = requestedDocuments.FindIndex(x => pendingNote.DossierSearchInformation != null && string.Equals(x.DocumentId, pendingNote.DossierSearchInformation.NoteId.ToString(), StringComparison.OrdinalIgnoreCase));
                MoveDocument(responseDocuments, fromIndex, toIndex);
            }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
        }

        /// <summary>
        /// Arrange the normal documents based on the sequence of result when requested.
        /// </summary>
        /// <param name="responseDocuments">The response documents.</param>
        /// <param name="requestedDocuments">The requested documents.</param>
        private static void ArrangeNormalDocuments(List<Model.BusinessModel.SearchV2.Document> responseDocuments, List<EmailResultDocumentMetadata> requestedDocuments)
        {
            var processNormalDocuments = responseDocuments.Where(s => s.DossierSearchInformation == null || !(s.DossierSearchInformation != null && s.DossierSearchInformation.NoteId > 0 && s.DossierSearchInformation.IsPendingNote)).ToList();
            foreach (var documents in processNormalDocuments)
            {
                var fromIndex = responseDocuments.FindIndex(x => string.Equals(x.Id, documents.Id, StringComparison.OrdinalIgnoreCase));
                var toIndex = requestedDocuments.FindIndex(x => string.Equals(x.DocumentId, documents.Id, StringComparison.OrdinalIgnoreCase));
                MoveDocument(responseDocuments, fromIndex, toIndex);
            }
        }

        /// <summary>
        /// Moves the document.
        /// </summary>
        /// <param name="responseDocuments">The response documents.</param>
        /// <param name="fromIndex">From index.</param>
        /// <param name="toIndex">To index.</param>
        private static void MoveDocument(IList<Model.BusinessModel.SearchV2.Document> responseDocuments, int fromIndex, int toIndex)
        {
            if (fromIndex != -1 && toIndex != -1 && fromIndex < responseDocuments.Count && toIndex < responseDocuments.Count && fromIndex != toIndex)
            {
                var document = responseDocuments[fromIndex];
                if (document != null)
                {
                    responseDocuments.RemoveAt(fromIndex);
                    responseDocuments.Insert(toIndex, document);
                }
            }
        }

        #endregion

    }
}
