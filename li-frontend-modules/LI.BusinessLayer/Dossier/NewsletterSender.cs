using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Dossier.FileGenerator;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.SearchV2;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using static System.FormattableString;
using Placeholder = LI.Core.Common.Constants.Placeholder;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Newsletter sender class
    /// </summary>
    public class NewsletterSender : BusinessBase, INewsletterSender
    {
        #region Member variables

        /// <summary>
        /// The newsletter unit of work
        /// </summary>
        private readonly INewsletterUnitOfWork _newsletterUnitOfWork;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier exporter
        /// </summary>
        private readonly IDossierExporter _dossierExporter;

        /// <summary>
        /// The dossier management
        /// </summary>
        private readonly IDossierManagement _dossierManagement;

        /// <summary>
        /// The file generator
        /// </summary>
        private readonly IFileGenerator _fileGenerator;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The structure dossier
        /// </summary>
        private readonly IStructureDossier _structureDossier;

        /// <summary>
        /// The dossier note XML generator
        /// </summary>
        private readonly IDossierNoteXmlGenerator _dossierNoteXmlGenerator;

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        /// <summary>
        /// The newsletter
        /// </summary>
        private readonly INewsletter _newsletter;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsletterSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="newsletterUnitOfWork">The newsletter unit of work.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierExporter">The dossier exporter.</param>
        /// <param name="dossierManagement">The dossier management.</param>
        /// <param name="fileGenerator">The file generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="structureDossier">The structure dossier.</param>
        /// <param name="dossierNoteXmlGenerator">The dossier note XML generator.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="newsletter">The newsletter.</param>
        public NewsletterSender(string subSiteCode, INewsletterUnitOfWork newsletterUnitOfWork, IDossierAuthorization dossierAuthorization, IDossierExporter dossierExporter, IDossierManagement dossierManagement, IFileGenerator fileGenerator, IMailManager mailManager, IStructureDossier structureDossier, IDossierNoteXmlGenerator dossierNoteXmlGenerator, IIndexer indexer, INewsletter newsletter)
        {
            _newsletterUnitOfWork = newsletterUnitOfWork;
            _dossierAuthorization = dossierAuthorization;
            _dossierExporter = dossierExporter;
            _dossierManagement = dossierManagement;
            _fileGenerator = fileGenerator;
            _mailManager = mailManager;
            _structureDossier = structureDossier;
            _dossierNoteXmlGenerator = dossierNoteXmlGenerator;
            _indexer = indexer;
            _newsletter = newsletter;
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
            _dossierExporter.SubSiteCode = subSiteCode;
            _dossierManagement.SubSiteCode = subSiteCode;
            _fileGenerator.SubSiteCode = subSiteCode;
            _structureDossier.SubSiteCode = subSiteCode;
            _dossierNoteXmlGenerator.SubSiteCode = subSiteCode;
            _indexer.SubSiteCode = subSiteCode;
            _newsletter.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _dossierExporter.UiCultureCode = uiCultureCode;
            _dossierManagement.UiCultureCode = uiCultureCode;
            _fileGenerator.UiCultureCode = uiCultureCode;
            _structureDossier.UiCultureCode = uiCultureCode;
            _dossierNoteXmlGenerator.UiCultureCode = uiCultureCode;
            _indexer.UiCultureCode = uiCultureCode;
            _newsletter.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the dossier subscription.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>Returns dossier subscription detail.</returns>
        public ICollection<DossierSubscriptionResponse> GetDossierSubscription(ICollection<long> dossierIds)
        {
            _newsletterUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var response = _newsletterUnitOfWork.DossierRepository.GetDossierForNewsletter(dossierIds);
            if (response.HasData())
            {
                return response.Tables[0].Rows.Cast<DataRow>().Select(dataRow => new DossierSubscriptionResponse
                {
                    DossierId = dataRow.Field<long>("Id"),
                    DossierName = dataRow.Field<string>("Name"),
                    OwnerId = dataRow.Field<int>("UserId"),
                    OwnerEmail = dataRow.Field<string>("Email"),
                    IsDossierHasRecipient = Convert.ToBoolean(dataRow.Field<int>("IsHasRecipient"), CultureInfo.InvariantCulture),
                    SubSiteCode = dataRow.Field<string>("SubSiteCode"),
                    IsSendNewsletter = NewsletterEligibility.IsSendNewsletter(DateTime.Today, dataRow.Field<DateTime>("SubscribeFrom"), dataRow.Field<string>("SubscriptionFrequency")),
                    SubscriptionType = dataRow.Field<string>("SubscriptionFrequency")
                }).ToList();
            }
            return new List<DossierSubscriptionResponse>();
        }

        /// <summary>
        /// Sends the newsletter.
        /// </summary>
        /// <param name="request">The request data.</param>
        /// <returns>
        /// Returns the response.
        /// </returns>
        public string SendNewsletter(SendNewsletterRequest request)
        {
            var responseStatus = ResponseStatus.NoAccess;
            if (request?.SearchRequest?.DossierId == null || request.SearchRequest.UserId == 0)
            {
                return responseStatus;
            }
            var dossierId = request.SearchRequest.DossierId ?? 0;
            if (!_dossierAuthorization.AuthorizeDossierAccess(request.SearchRequest.UserId, new List<long> { dossierId }, DossierAuthorizationMode.WriteAccess))
            {
                return responseStatus;
            }
            if (!request.IsPreview && request.NewsletterDistributionRequest != null && request.NewsletterDistributionRequest.UserId > 0)
            {
                var status = SaveNewsletter(request, dossierId);
                if (!string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return status;
                }
            }

            var dossierPdfExportRequest = new DossierPdfExportRequest
            {
                DossierId = dossierId,
                UserId = request.SearchRequest.UserId,
                IsSendNewsletterCall = true
            };
            var searchResponse = _dossierExporter.GetDocumentsForNewsletter(dossierPdfExportRequest);
            if (searchResponse.Count <= 0)
            {
                return ResponseStatus.DocumentNotFound;
            }


            var userDetail = _newsletterUnitOfWork.AppUserRepository.GetUserDetail(request.SearchRequest.UserId);
            if (userDetail == null)
            {
                return responseStatus;
            }
            var userEmail = userDetail.Email;
            var companyId = userDetail.CompID;
            var pdfRequest = _dossierExporter.GetDossierDataForPdfRequest(dossierPdfExportRequest, searchResponse, companyId);
            var pdfFileGenerator = _fileGenerator.GenerateDocument(pdfRequest);
            if (pdfFileGenerator.HasItem() && dossierId > 0)
            {
                SendMail(request, dossierId, userEmail, searchResponse, pdfFileGenerator);

                if (request.IsPreview)
                {
                    responseStatus = ResponseStatus.Success;
                }
                else
                {
                    _newsletterUnitOfWork.DossierRepository.UpdateLastNewsletterSentOn(dossierId);
                    if (!request.SearchRequest.ParentNewsletterId.HasValue)
                    {
                        var companyName = _newsletterUnitOfWork.CompanyRepository.GetCompanyNameById(companyId);
                        var isAllowDeletionAfterNewsletterSent = _newsletterUnitOfWork.DossierRepository.IsAllowDeletionAfterNewsletterSent(dossierId);
                        if (request.NewsletterDistributionRequest != null && string.Equals(request.NewsletterDistributionRequest.SubscriptionType, NewsletterSubscriptionType.Daily, StringComparison.OrdinalIgnoreCase))
                        {
                            DeleteDossierDocuments(isAllowDeletionAfterNewsletterSent, dossierId, request.NewsletterDistributionRequest.UserId);
                        }
                        else
                        {
                            var archiveDossierId = GetArchiveDossierId(request, dossierId);
                            pdfRequest.ArchiveDossierId = archiveDossierId;
                            _structureDossier.FillArchiveDossier(dossierId, pdfRequest.ArchiveDossierId ?? 0, isAllowDeletionAfterNewsletterSent);
                            CrabDossierNote(pdfRequest.ArchiveDossierId ?? 0, CrabActionType.Update, companyName, request.SearchRequest.UserId);
                            if (!isAllowDeletionAfterNewsletterSent)
                            {
                                CrabDossierNote(dossierId, CrabActionType.Upload, companyName, request.SearchRequest.UserId);
                            }
                        }
                        _newsletterUnitOfWork.DossierHeaderAlertMappingRepository.UpdateNewResultsCount(dossierId);
                    }

                    responseStatus = ResponseStatus.Success;
                }
            }

            return responseStatus;
        }

        /// <summary>
        /// Gets the archive dossier identifier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns archive dossier id.
        /// </returns>
        private long? GetArchiveDossierId(SendNewsletterRequest requestData, long dossierId)
        {
            long? archiveDossierId = null;
            if (!requestData.SearchRequest.ParentNewsletterId.HasValue && !requestData.IsPreview)
            {
                var dossierData = _newsletterUnitOfWork.DossierRepository.GetDossierDetailsByDossierId(dossierId);
                if (dossierData != null)
                {
                    var newsletterName = GetDossierName(dossierData.Name);
                    var newsletterOwnerId = dossierData.UserID;
                    newsletterName = Invariant($"{newsletterName}; {TextResourceManager.GetResource(TextResourceKeys.NewsletterEdition, UiCultureCode)} {DateTime.Now.Date.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture)}");
                    var request = new DossierRequest
                    {
                        UserId = requestData.SearchRequest.UserId,
                        DossierName = newsletterName,
                        ParentNewsletterId = dossierId,
                        NewsletterOwnerId = newsletterOwnerId,
                        DossierType = DossierType.Dossier
                    };
                    var response = _dossierManagement.CreateDossier(request);
                    if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        archiveDossierId = response.DossierId;
                    }
                }
            }
            return archiveDossierId;
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userEmail">The user email.</param>
        /// <param name="searchResponse">The search response.</param>
        /// <param name="pdfFileGenerator">The PDF file generator.</param>
        private void SendMail(SendNewsletterRequest requestData, long dossierId, string userEmail, SearchResponse searchResponse, byte[] pdfFileGenerator)
        {
            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                var dossierOwnerName = _newsletterUnitOfWork.DossierRepository.GetDossierOwnerName(dossierId);
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    FromName = dossierOwnerName,
                    ReplyToEmail = userEmail,
                    ReplyToName = dossierOwnerName,
                    ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true
                };
                var templatePlaceHolders = new Dictionary<string, string> { { Placeholder.NewsletterName, searchResponse.DossierData.Name.Trim() }, { Placeholder.MessageText, !string.IsNullOrWhiteSpace(searchResponse.DossierData.Note) ? searchResponse.DossierData.Note : "--" } };
                _mailManager.GlobalPlaceholders = requestData.EmailTemplateData?.GlobalPlaceholders;
                _mailManager.TemplatePlaceholders = templatePlaceHolders;
                _mailManager.TemplateKey = Core.Common.Constants.Template.Newsletter;
                _mailManager.UiCultureCode = UiCultureCode;
                _mailManager.SetTemplate();
                _mailManager.Subject = searchResponse.DossierData.Name;
                var fileName = PathFormatter.RemoveInvalidCharsFromFileName(searchResponse.DossierData.Name.Replace(" ", "_")) + FileExtension.Pdf;
                if (!requestData.IsPreview)
                {
                    var finalRecipients = new List<string> { userEmail };
                    finalRecipients.AddRange(GetNewsletterRecipientsEmails(dossierId));
                    bool useBccToSendNewsletter;
                    if (requestData.NewsletterDistributionRequest != null)
                    {
                        useBccToSendNewsletter = requestData.NewsletterDistributionRequest.UseBccToSendNewsletter;
                        _newsletterUnitOfWork.DossierRepository.UpdateUseBccToSendNewsletter(dossierId, requestData.NewsletterDistributionRequest.UseBccToSendNewsletter);
                    }
                    else
                    {
                        useBccToSendNewsletter = _newsletterUnitOfWork.DossierRepository.GetDossierUseBccToSendNewsletter(dossierId);
                    }
                    var emailBatches = EmailHelper.SeparateEmailBatches(finalRecipients, ConfigurationParameter.MaximumEmailRecipientLimit);
                    if (emailBatches != null && emailBatches.Count > 0)
                    {
                        foreach (var emailBatch in emailBatches)
                        {
                            mailData.Bcc = string.Empty;
                            mailData.Cc = string.Empty;
                            mailData.MailAttachment.Clear();
                            if (useBccToSendNewsletter)
                            {
                                mailData.Bcc = emailBatch;
                            }
                            else
                            {
                                mailData.Cc = emailBatch;
                            }
                            using (var stream = new MemoryStream(pdfFileGenerator))
                            {
                                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType(ContentType.Pdf) });
                                _mailManager.SendMail(mailData);
                            }
                        }
                    }
                }
                else
                {
                    mailData.ToEmail = userEmail;
                    using (var stream = new MemoryStream(pdfFileGenerator))
                    {
                        mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType(ContentType.Pdf) });
                        _mailManager.SendMail(mailData);
                    }
                }
            }
        }

        /// <summary>
        /// Saves the newsletter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        private string SaveNewsletter(SendNewsletterRequest requestData, long dossierId)
        {
            var responseStatus = _newsletter.SaveNewsletterDistribution(requestData.NewsletterDistributionRequest);
            if (!string.Equals(responseStatus, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                return responseStatus;
            }

            var recipientCount = _newsletterUnitOfWork.NewsletterRecipientRepository.GetRecipientCount(dossierId);
            return recipientCount == 0 ? ResponseStatus.UserNotFound : responseStatus;
        }

        /// <summary>
        /// Crabs the dossier note.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="action">The action.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="userId">The user identifier.</param>
        private void CrabDossierNote(long dossierId, string action, string companyName, int userId)
        {
            var dossierNoteDocuments = new List<DossierNoteDocument>();
            var dossierNoteDetails = _newsletterUnitOfWork.DossierNoteRepository.GetDossierNoteDetails(dossierId);
            if (dossierNoteDetails != null && dossierNoteDetails.Count > 0)
            {
                foreach (var dossierNote in dossierNoteDetails)
                {
                    dossierNoteDocuments.Add(new DossierNoteDocument
                    {
                        Author = dossierNote.Authors.RemoveASCIIControlCharacters(),
                        UserId = dossierNote.UserID,
                        DossierId = dossierNote.DossierId,
                        IsPublic = dossierNote.IsPublic,
                        NoteId = dossierNote.ID,
                        Link = dossierNote.Url.RemoveASCIIControlCharacters(),
                        PublicationDate = dossierNote.PublicationDate,
                        Text = dossierNote.Text.RemoveASCIIControlCharacters(),
                        Title = dossierNote.Title.RemoveASCIIControlCharacters()
                    });
                }
                var dossierNoteXml = string.Empty;
                if (string.Equals(action, CrabActionType.Update, StringComparison.OrdinalIgnoreCase))
                {
                    dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForUpdateDossierNote(dossierNoteDocuments);
                }
                if (string.Equals(action, CrabActionType.Upload, StringComparison.OrdinalIgnoreCase))
                {
                    dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForAddDossierNote(dossierNoteDocuments);
                }
                _indexer.PostData(dossierNoteXml, action, companyName, userId);
            }
        }

        /// <summary>
        /// Gets the name of the dossier.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns dossier name
        /// </returns>
        private static string GetDossierName(string name)
        {
            var dossierName = name;
            if (!string.IsNullOrWhiteSpace(name) && name.Length > ConfigurationParameter.DossierNameLength)
            {
                dossierName = string.Format(CultureInfo.InvariantCulture, "{0} {1}", dossierName.Substring(0, ConfigurationParameter.DossierNameLength).Trim(), TextSymbol.MoreDots);
            }
            return dossierName;
        }

        /// <summary>
        /// Gets the newsletter recipients emails.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns newsletter recipients emails.
        /// </returns>
        private ICollection<string> GetNewsletterRecipientsEmails(long newsletterId)
        {
            var recipientsEmails = new List<string>();
            _newsletterUnitOfWork.NewsletterRecipientRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var recipients = _newsletterUnitOfWork.NewsletterRecipientRepository.GetNewsletterRecipientsDetails(newsletterId);
            if (recipients.HasData())
            {
                if (recipients.Tables[0].Rows.Count > 0)
                {
                    recipientsEmails = recipients.Tables[0].AsEnumerable().Select(dr => dr.Field<string>("Email")).ToList();
                }
                if (recipients.Tables.Count == 2 && recipients.Tables[1].Rows.Count > 0)
                {
                    recipientsEmails = recipients.Tables[1].AsEnumerable().Select(dr => dr.Field<string>("Email")).ToList();
                }
            }
            return recipientsEmails;
        }

        /// <summary>
        /// Deletes the dossier documents.
        /// </summary>
        /// <param name="isAllowDeletionAfterNewsletterSent">is allow deletion after newsletter sent.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void DeleteDossierDocuments(bool isAllowDeletionAfterNewsletterSent, long dossierId, int userId)
        {
            if (isAllowDeletionAfterNewsletterSent)
            {
                var documentDetails = _newsletterUnitOfWork.DossierDocRepository.GetDossierDocuments(dossierId);
                if (documentDetails.HasItem())
                {
                    var noteIds = documentDetails.Where(x => x.DocType == DossierDocumentType.Note && x.DossierID == dossierId).Select(x => x.DossierNoteID ?? 0).ToList();
                    var documentIds = documentDetails.Where(x => x.DocType != DossierDocumentType.Header && x.DocType != DossierDocumentType.Note).Select(x => x.DocumentID).ToList();
                    var dossierNotesToDelete = GetDeletedDossierDocumentIds(dossierId, noteIds, documentDetails, userId);
                    _newsletterUnitOfWork.DossierDocRepository.DeleteByDocumentIds(dossierId, documentIds);
                    _dossierNoteXmlGenerator.GenerateXmlForDeleteDossierNote(dossierNotesToDelete.ToList());
                }
            }
        }

        /// <summary>
        /// Gets the deleted dossier document ids.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <param name="dossierDetails">The dossier details.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier document ids
        /// </returns>
        private ICollection<string> GetDeletedDossierDocumentIds(long dossierId, ICollection<long> noteIds, ICollection<DossierDocDTO> dossierDetails, int userId)
        {
            var dossierDocumentsIds = new List<string>();
            var noteIdsToDelete = new List<long>();
            _newsletterUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierNoteData = _newsletterUnitOfWork.DossierNoteRepository.GetDossierNoteData(dossierId, noteIds);
            if (dossierNoteData.HasData())
            {
                var detachNoteDocumentIds = dossierNoteData.Tables[0].AsEnumerable().Select(dr => dr.Field<string>("DocumentID")).ToList();
                var detachNoteData = _newsletterUnitOfWork.DossierNoteRepository.GetDetachedNoteData(userId, dossierId, detachNoteDocumentIds);
                if (detachNoteData.HasItem())
                {
                    var detachedNotesToDelete = detachNoteData.Select(x => x.ID).ToList();
                    var noteDocumentIds = detachNoteData.Select(x => x.DocumentID).ToList();
                    dossierDocumentsIds.AddRange(noteDocumentIds);
                    noteIdsToDelete.AddRange(detachedNotesToDelete);
                    _newsletterUnitOfWork.DossierDocRepository.DeleteByDossierNoteIds(dossierId, noteIdsToDelete);
                }
            }

            var documentIds = dossierDetails.Where(x => !string.Equals(x.DocType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase)).Select(x => x.DocumentID).ToList();
            var attachedNoteData = _newsletterUnitOfWork.DossierDocRepository.GetAttachedNoteDetail(dossierId, documentIds);
            if (attachedNoteData.HasItem())
            {
                noteIdsToDelete.AddRange(attachedNoteData.Where(x => x.DossierNoteID.HasValue).Select(x => x.DossierNoteID.Value).ToList());
                dossierDocumentsIds.AddRange(attachedNoteData.Select(x => x.DocumentID));
            }
            _newsletterUnitOfWork.DocumentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(noteIdsToDelete);
            _newsletterUnitOfWork.DossierNoteRepository.DeleteByIds(noteIdsToDelete);
            return dossierDocumentsIds;
        }

        #endregion
    }
}