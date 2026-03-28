using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier.FileGenerator;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.Search;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.SearchV2;
using LI.Resources.Localization;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using SearchOption = LI.Model.BusinessModel.SearchV2.SearchOption;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier exporter class.
    /// </summary>
    public class DossierExporter : BusinessBase, IDossierExporter
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier detail provider
        /// </summary>
        private readonly IDossierDetailProvider _dossierDetailProvider;

        /// <summary>
        /// The text searcher
        /// </summary>
        private readonly ITextSearcher _textSearcher;

        /// <summary>
        /// The dossier note status updater
        /// </summary>
        private readonly IDossierNoteStatusUpdater _dossierNoteStatusUpdater;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The dossier document parser
        /// </summary>
        private readonly IDossierDocumentParser _dossierDocumentParser;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The file generator
        /// </summary>
        private readonly IFileGenerator _fileGenerator;

        /// <summary>
        /// The XML generator
        /// </summary>
        private readonly IXmlGenerator _xmlGenerator;

        /// <summary>
        /// The user email history manager
        /// </summary>
        private readonly IUserEmailHistoryManager _userEmailHistoryManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierExporter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="userEmailHistoryManager">The user email history manager.</param>
        /// <param name="dossierDetailProvider">The dossier detail provider.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="dossierNoteStatusUpdater">The dossier note status updater.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="dossierDocumentParser">The dossier document parser.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="fileGenerator">The file generator.</param>
        /// <param name="xmlGenerator">The XML generator.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public DossierExporter(string subSiteCode, IDossierAuthorization dossierAuthorization, IUserEmailHistoryManager userEmailHistoryManager, IDossierDetailProvider dossierDetailProvider, ITextSearcher textSearcher, IDossierNoteStatusUpdater dossierNoteStatusUpdater, IAppUserRepository appUserRepository, ISolrDocumentParser solrDocumentParser, IDossierDocumentParser dossierDocumentParser, IMailManager mailManager, IDossierRepository dossierRepository, IFileGenerator fileGenerator, IXmlGenerator xmlGenerator)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _dossierAuthorization = dossierAuthorization;
            _userEmailHistoryManager = userEmailHistoryManager;
            _dossierDetailProvider = dossierDetailProvider;
            _textSearcher = textSearcher;
            _dossierNoteStatusUpdater = dossierNoteStatusUpdater;
            _appUserRepository = appUserRepository;
            _solrDocumentParser = solrDocumentParser;
            _dossierDocumentParser = dossierDocumentParser;
            _mailManager = mailManager;
            _dossierRepository = dossierRepository;
            _fileGenerator = fileGenerator;
            _xmlGenerator = xmlGenerator;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _userEmailHistoryManager.SubSiteCode = subSiteCode;
            _dossierDetailProvider.SubSiteCode = subSiteCode;
            _textSearcher.SubSiteCode = subSiteCode;
            _dossierNoteStatusUpdater.SubSiteCode = subSiteCode;
            _solrDocumentParser.SubSiteCode = subSiteCode;
            _dossierDocumentParser.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _xmlGenerator.SubSiteCode = subSiteCode;
            _fileGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _userEmailHistoryManager.UiCultureCode = uiCultureCode;
            _dossierDetailProvider.UiCultureCode = uiCultureCode;
            _textSearcher.UiCultureCode = uiCultureCode;
            _dossierNoteStatusUpdater.UiCultureCode = uiCultureCode;
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _dossierDocumentParser.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _xmlGenerator.UiCultureCode = uiCultureCode;
            _fileGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
        /// <returns>Returns the status after exporting dossier.</returns>
        public string Export(DossierPdfExportRequest dossierPdfExportRequest)
        {
            if (dossierPdfExportRequest != null && dossierPdfExportRequest.DossierId > 0 && dossierPdfExportRequest.UserId > 0)
            {
                if (IsAuthorizeDossierAccess(dossierPdfExportRequest.UserId, dossierPdfExportRequest.DossierId))
                {
                    var searchRequest = GetSearchRequest(dossierPdfExportRequest);
                    var searchResponse = GetDocuments(searchRequest);
                    if (searchResponse != null && searchResponse.Documents != null && searchResponse.Documents.Count > 0)
                    {
                        var dossierExportRequest = GetDossierDataForPdfRequest(dossierPdfExportRequest, searchResponse, _textSearcher.CompanyId);
                        var responseData = string.Equals(dossierPdfExportRequest.ExportType, DocumentExportType.DossierExportXml, StringComparison.OrdinalIgnoreCase) ? _xmlGenerator.GenerateDocument(dossierExportRequest) : _fileGenerator.GenerateDocument(dossierExportRequest);
                        if (responseData != null && responseData.Length > 0)
                        {
                            SendMail(dossierPdfExportRequest, searchResponse, responseData);
                            _userEmailHistoryManager.Update(dossierPdfExportRequest.Recipients, dossierPdfExportRequest.UserId);
                        }
                        return ResponseStatus.Success;
                    }
                    return ResponseStatus.DocumentNotFound;
                }
                return ResponseStatus.NoAccess;
            }
            return null;
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
        /// <returns>Returns documents for sending news letter</returns>
        public SearchResponse GetDocumentsForNewsletter(DossierPdfExportRequest dossierPdfExportRequest)
        {
            if (dossierPdfExportRequest != null && dossierPdfExportRequest.DossierId > 0 && dossierPdfExportRequest.UserId > 0)
            {
                if (IsAuthorizeDossierAccess(dossierPdfExportRequest.UserId, dossierPdfExportRequest.DossierId))
                {
                    var searchRequest = GetSearchRequest(dossierPdfExportRequest);
                    searchRequest.SearchOption.IsSendNewsletterCall = true;
                    var searchResponse = GetDocuments(searchRequest);
                    return searchResponse.Count > 0 ? searchResponse : new SearchResponse { Status = ResponseStatus.DocumentNotFound };
                }
                return new SearchResponse { Status = ResponseStatus.NoAccess };
            }
            return null;
        }

        /// <summary>
        /// Determines whether is authorize dossier access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// True, if is authorize dossier access; otherwise, false.
        /// </returns>
        private bool IsAuthorizeDossierAccess(int userId, long dossierId)
        {
            return _dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.Access);
        }

        /// <summary>
        /// Gets the dossier data for PDF request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResponse">The search response.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dossier data for pdf request.
        /// </returns>
        public FileGenerator.DossierData GetDossierDataForPdfRequest(DossierPdfExportRequest request, SearchResponse searchResponse, int companyId)
        {
            var dossierData = new FileGenerator.DossierData
            {
                UserId = request.UserId,
                CompanyId = companyId,
                DossierId = request.DossierId,
                OwnerName = _dossierRepository.GetDossierOwnerName(request.DossierId),
                ResultCount = request.IsExportSubDossierCall ? searchResponse.Documents.Where(x => x.ResultDocumentType != ResultDocumentType.SubDossier).ToList().Count : searchResponse.Count,
                DossierInformation = searchResponse.DossierData,
                CurrentDate = DateTime.Now
            };
            dossierData.Documents.AddRange(searchResponse.Documents);
            return dossierData;
        }

        /// <summary>
        /// Gets the search request.
        /// </summary>
        /// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
        /// <returns>Returns search request.</returns>
        private static SearchRequest GetSearchRequest(DossierPdfExportRequest dossierPdfExportRequest)
        {
            return new SearchRequest
            {
                DossierId = dossierPdfExportRequest.DossierId,
                SubDossierId = dossierPdfExportRequest.SubDossierId,
                UserId = dossierPdfExportRequest.UserId,
                StartOffset = 0,
                Sort = TextSearchSortOrder.RelevanceDesc,
                SearchType = SearchType.Dossier,
                SearchOption = new SearchOption { IsExportDossierCall = true, IsExportSubDossierCall = dossierPdfExportRequest.IsExportSubDossierCall }
            };
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>Returns documents</returns>
        private SearchResponse GetDocuments(SearchRequest searchRequest)
        {
            var searchResponse = new SearchResponse();
            if (searchRequest.DossierId != null) _dossierNoteStatusUpdater.Update(searchRequest.DossierId.Value);
            _dossierDetailProvider.SetDossierData(searchRequest, searchResponse);
            _textSearcher.Reset();
            var userData = _appUserRepository.GetBasicInformation(searchRequest.UserId);
            if (userData != null)
            {
                _textSearcher.CompanyId = userData.CompID;
            }
            DocumentSolrSearch(searchRequest, searchResponse);
            if (searchResponse.Count > 0)
            {
                _dossierDetailProvider.SetAttachedNotes(searchRequest, searchResponse);
                _dossierDetailProvider.PlugSubDossiers(searchRequest, searchResponse);
                searchResponse.Status = ResponseStatus.Success;
            }
            return searchResponse;
        }

        /// <summary>
        /// Documents the solr search.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <param name="searchResponse">The search response.</param>
        private void DocumentSolrSearch(SearchRequest searchRequest, SearchResponse searchResponse)
        {
            var dossierDocuments = _dossierDetailProvider.GetDossierDocuments(searchRequest);
            if (dossierDocuments.Count > 0)
            {
                var totalDocumentFound = dossierDocuments.Count;
                _textSearcher.UserId = searchRequest.UserId;
                _textSearcher.DossierType = searchResponse.DossierData.DossierType;
                _textSearcher.DossierDocuments.Clear();
                _textSearcher.DossierDocuments.AddRange(dossierDocuments);
                searchRequest.SearchOption.PreventGrouping = true;
                searchRequest.SearchOption.PreventDocumentLinks = true;
                searchRequest.SearchOption.PreventAlternativePublications = true;
                _textSearcher.PreventFaceting = true;
                var totalDocumentFromSolr = 0;
                int documentRetrivedFromSolr;
                var documents = new List<SolrDocument>();
                do
                {
                    var result = _textSearcher.Search(searchRequest);
                    documentRetrivedFromSolr = result.Documents?.Count ?? 0;
                    if (documentRetrivedFromSolr != 0 && result.Documents != null && result.Documents.Count > 0)
                    {
                        searchRequest.StartOffset += documentRetrivedFromSolr;
                        totalDocumentFromSolr += documentRetrivedFromSolr;
                        documents.AddRange(result.Documents);
                    }
                } while (totalDocumentFound > totalDocumentFromSolr && documentRetrivedFromSolr != 0);
                searchResponse.Count = totalDocumentFromSolr;
                ParseDocument(documents, searchRequest, searchResponse);
            }
        }

        /// <summary>
        /// Parses the document.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="searchRequest">The search request.</param>
        /// <param name="searchResponse">The search response.</param>
        private void ParseDocument(ICollection<SolrDocument> solrDocuments, SearchRequest searchRequest, SearchResponse searchResponse)
        {
            _solrDocumentParser.SearchType = searchRequest.SearchType;
            _solrDocumentParser.ExpandedResults.Clear();
            _solrDocumentParser.TopResults.Clear();
            _solrDocumentParser.CompanyId = _textSearcher.CompanyId;
            _solrDocumentParser.UserId = searchRequest.UserId;
            _solrDocumentParser.DossierId = searchRequest.DossierId;
            _solrDocumentParser.IncludeSearchTypeInUrl = true;
            var documents = _solrDocumentParser.Parse(solrDocuments);
            _dossierDocumentParser.IsDossierExportCall = true;
            if (searchRequest.DossierId != null) _dossierDocumentParser.ParseDossierDocuments(documents, searchRequest.DossierId.Value);
            searchResponse.Documents.AddRange(documents);
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
        /// <param name="searchResponse">The search response.</param>
        /// <param name="content">The content.</param>
        private void SendMail(DossierPdfExportRequest dossierPdfExportRequest, SearchResponse searchResponse, byte[] content)
        {
            var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.DossierName, searchResponse.DossierData.Name.Trim() }, { Core.Common.Constants.Placeholder.MessageText, !string.IsNullOrWhiteSpace(dossierPdfExportRequest.ExtraText) ? dossierPdfExportRequest.ExtraText.Trim() : "--" } };
            _mailManager.SubSiteCode = SubSiteCode;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.TemplateKey = string.Equals(dossierPdfExportRequest.ExportType, DocumentExportType.DossierExportXml, StringComparison.OrdinalIgnoreCase) ? Template.DossierExportXml : Template.DossierExportPdf;
            var callerDetail = _appUserRepository.GetBasicInformation(dossierPdfExportRequest.UserId);
            if (dossierPdfExportRequest.EmailTemplateData != null)
            {
                _mailManager.GlobalPlaceholders = dossierPdfExportRequest.EmailTemplateData.GlobalPlaceholders;
            }
            _mailManager.SetTemplate();
            if (!string.IsNullOrWhiteSpace(dossierPdfExportRequest.Topic))
            {
                _mailManager.Subject = dossierPdfExportRequest.Topic.Trim();
            }
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                ReplyToEmail = callerDetail.Email,
                ReplyToName = callerDetail.FullName,
                IsHtmlBody = true
            };
            var fileExtension = string.Equals(dossierPdfExportRequest.ExportType, DocumentExportType.DossierExportXml, StringComparison.OrdinalIgnoreCase) ? FileExtension.Xml : FileExtension.Pdf;
            var fileName = string.Concat(TextResourceManager.GetResource(TextResourceKeys.Dossier, UiCultureCode), "_", PathFormatter.RemoveInvalidCharsFromFileName(searchResponse.DossierData.Name.Replace(" ", "_")), fileExtension);
            if (dossierPdfExportRequest.Recipients != null && dossierPdfExportRequest.Recipients.Count > 0)
            {
                var isSentMailToOwner = false;
                foreach (var receipient in dossierPdfExportRequest.Recipients)
                {
                    mailData.Cc = string.Empty;
                    mailData.ToEmail = receipient;
                    mailData.MailAttachment.Clear();
                    using (var stream = new MemoryStream(content))
                    {
                        mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType("application/" + fileExtension) });
                        if (dossierPdfExportRequest.IsEmailToOwner && !isSentMailToOwner)
                        {
                            mailData.Cc = callerDetail.Email;
                            isSentMailToOwner = true;
                            _mailManager.SendMail(mailData);
                        }
                        else
                        {
                            _mailManager.SendMail(mailData);
                        }
                    }
                }
            }
            else
            {
                using (var stream = new MemoryStream(content))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType("application/" + fileExtension) });
                    mailData.ToEmail = callerDetail.Email;
                    _mailManager.SendMail(mailData);
                }
            }
        }

        #endregion
    }
}