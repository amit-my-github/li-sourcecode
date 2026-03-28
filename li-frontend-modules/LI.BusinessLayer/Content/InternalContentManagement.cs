using AutoMapper;
using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Content.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Content;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using InternalContent = LI.Data.Entity.InternalContent;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Internal content management class
    /// </summary>
    public class InternalContentManagement : BusinessBase, IInternalContentManagement
    {
        #region Member variables

        /// <summary>
        /// The internal content unit of work
        /// </summary>
        private readonly IInternalContentUnitOfWork _internalContentUnitOfWork;

        /// <summary>
        /// The access code provider
        /// </summary>
        private readonly IAccessCodeProvider _accessCodeProvider;

        /// <summary>
        /// The internal content helper
        /// </summary>
        private readonly IInternalContentHelper _internalContentHelper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the InternalContentManagement class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeProvider">The access code provider.</param>
        /// <param name="internalContentHelper">The internal content helper.</param>
        /// <param name="internalContentUnitOfWork">The internal content unit of work.</param>
        public InternalContentManagement(string subSiteCode, IAccessCodeProvider accessCodeProvider, IInternalContentHelper internalContentHelper, IInternalContentUnitOfWork internalContentUnitOfWork)
        {
            _accessCodeProvider = accessCodeProvider;
            _internalContentHelper = internalContentHelper;
            _internalContentUnitOfWork = internalContentUnitOfWork;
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
            _accessCodeProvider.SubSiteCode = subSiteCode;
            _internalContentHelper.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeProvider.UiCultureCode = uiCultureCode;
            _internalContentHelper.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns status of save internal content</returns>
        public string Save(SaveInternalContentRequest request)
        {
            var status =  ResponseStatus.Invalid;
            if (request != null && request.CompanyId > 0)
            {
                var internalContent = Mapper.Map<SaveInternalContentRequest, InternalContent>(request);
                if (internalContent != null)
                {   
                    var isNewInternalContent = !request.Id.HasValue || request.Id.Value == 0;
                    long internalContentId;
                    if (!isNewInternalContent)
                    {
                        internalContentId = request.Id.Value;                        
                        internalContent.Version = InternalContentVersion.Version2;
                        var isAuthorised = _internalContentUnitOfWork.InternalContentRepository.IsExist(internalContentId, request.CompanyId);
                        if (isAuthorised)
                        {
                            request.DocumentId = _internalContentUnitOfWork.InternalContentRepository.GetInternalContentDocumentId(internalContentId, request.CompanyId);
                            if (string.Equals(request.FileOperation, FileOperation.Remove, StringComparison.OrdinalIgnoreCase))
                            {
                                var isRemoved = RemoveInternalContentAttachment(new DeleteInternalContentRequest { UserId = request.UserId, CompanyId = request.CompanyId, InternalContentId = internalContentId, PreventSyncFileInformation = true });
                                if (isRemoved)
                                {
                                    ResetFileInformation(internalContent);
                                    request.IsFileUploaded = false;
                                    request.IsUploadedToBackEnd = false;
                                    request.UploadedFileName = string.Empty;
                                    request.FileLocation = string.Empty;
                                }
                            }
                            var isInternalContentUpdated = _internalContentUnitOfWork.InternalContentRepository.Update(internalContent);
                            if (!isInternalContentUpdated)
                            {
                                if (string.Equals(request.FileOperation, FileOperation.Upload, StringComparison.OrdinalIgnoreCase))
                                {
                                    RemoveInternalContentAttachment(new DeleteInternalContentRequest { UserId = request.UserId, CompanyId = request.CompanyId, InternalContentId = internalContentId });
                                }
                                return status;
                            }
                        }
                        else
                        {
                            return ResponseStatus.Invalid;
                        }
                    }
                    else
                    {
                        internalContentId = _internalContentUnitOfWork.InternalContentRepository.Add(internalContent);
                    }

                    if (internalContentId > 0)
                    {
                        request.Id = internalContentId;
                        SaveAuthors(internalContentId, request.Authors, isNewInternalContent);
                        SaveKeywords(internalContentId, request.Keywords, isNewInternalContent);
                        SaveLawAreas(internalContentId, request.LawAreas, isNewInternalContent);
                        status = SendInternalContentXml(isNewInternalContent, request);                        
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Deletes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted document identifiers
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<string> Delete(DeleteInternalContentRequest request)
        {
            var deletedDocuments = new List<string>();
            if (request != null && request.CompanyId > 0 && request.UserId > 0 && request.DocumentIds.Count > 0)
            {
                var internalContents = _internalContentUnitOfWork.InternalContentRepository.GetInternalContents(request.DocumentIds, request.CompanyId);
                if (internalContents.Count == request.DocumentIds.Count)
                {
                    var companyName = _internalContentUnitOfWork.CompanyRepository.GetCompanyNameById(request.CompanyId);
                    foreach (var internalContent in internalContents)
                    {
                        if (!string.IsNullOrWhiteSpace(internalContent.DocumentId))
                        {
                            try
                            {
                                var response = _internalContentHelper.Delete(companyName, internalContent.DocumentId);
                                if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                                {
                                    var isRemovedAttachment = false;
                                    if (internalContent.IsFileUploaded && !string.IsNullOrWhiteSpace(internalContent.FileLocation))
                                    {
                                        isRemovedAttachment = RemoveInternalContentAttachment(new DeleteInternalContentRequest { UserId = request.UserId, CompanyId = request.CompanyId, InternalContentId = internalContent.Id, IsBatchRequest = true, PreventSyncFileInformation = true });
                                    }

                                    if (!internalContent.IsFileUploaded || isRemovedAttachment)
                                    {
                                        var status = _internalContentUnitOfWork.InternalContentRepository.Delete(internalContent.Id, request.CompanyId);
                                        if (status)
                                        {
                                            deletedDocuments.Add(internalContent.DocumentId);
                                            _internalContentHelper.LogUserAction(request.CompanyId, request.UserId, EventType.DeletedInternalContentDocument, string.Format(CultureInfo.InvariantCulture, "[InternalContentId]:{0}", internalContent.Id));
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "[KNOWHOW] Getting error while removing internal document ([ID]:{0}, [DocumentId]:{1}), [Error-Message]:{2}", internalContent.Id, internalContent.DocumentId, ex.Message));
                            }
                        }
                    }
                }
            }
            return deletedDocuments;
        }

        /// <summary>
        /// Removes the internal content attachment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return status of remove internal content attachment
        /// </returns>
        public bool RemoveInternalContentAttachment(DeleteInternalContentRequest request)
        {
            var isRemoved = false;
            if (request != null && request.InternalContentId > 0 && request.CompanyId > 0)
            {
                var internalContent = _internalContentUnitOfWork.InternalContentRepository.GetInternalContent(request.InternalContentId, request.CompanyId, string.Empty);
                if (internalContent != null && !string.IsNullOrWhiteSpace(internalContent.FileLocation))
                {
                    isRemoved = _internalContentHelper.RemoveInternalContentAttachment(request.CompanyId, internalContent.Id, internalContent.FileLocation, request.IsBatchRequest);
                    if (isRemoved && !request.PreventSyncFileInformation)
                    {
                        ResetFileInformation(internalContent);
                        _internalContentUnitOfWork.InternalContentRepository.UpdateInternalContentUploadInformation(internalContent);
                    }
                }
            }
            return isRemoved;
        }

        /// <summary>
        /// Resets the file information.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        private static void ResetFileInformation(InternalContent internalContent)
        {
            internalContent.FileLocation = string.Empty;
            internalContent.IsFileUploaded = false;
            internalContent.IsUploadedToBackEnd = false;
            internalContent.UploadedFileName = string.Empty;
        }

        /// <summary>
        /// Saves the authors.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="authors">The authors.</param>
        /// <param name="isNewInternalContent">if set to <c>true</c> when request is for new internal content.</param>
        private void SaveAuthors(long internalContentId, ICollection<string> authors, bool isNewInternalContent)
        {
            var authorsToAdd = new List<InternalContentAuthor>();
            var authorsToDelete = new List<long>();
            var existingInternalContentAuthors = isNewInternalContent ? null : _internalContentUnitOfWork.InternalContentAuthorRepository.GetAuthors(internalContentId);
            if (existingInternalContentAuthors != null && existingInternalContentAuthors.Count > 0)
            {
                if (authors != null && authors.Count > 0)
                {
                    var missingAuthors = existingInternalContentAuthors.Where(x => !authors.Contains(x.Author)).Select(x => x.Id).ToList();
                    if (missingAuthors.Count > 0)
                    {
                        authorsToDelete.AddRange(missingAuthors);
                    }
                    var newAuthors = authors.Where(x => !existingInternalContentAuthors.Any(y => string.Equals(y.Author, x, StringComparison.Ordinal))).Select(x => x).ToList();
                    if (newAuthors.Count > 0)
                    {
                        authorsToAdd.AddRange(newAuthors.Select(x => new InternalContentAuthor { InternalContentId = internalContentId, Author = x }));
                    }
                }
                else
                {
                    authorsToDelete.AddRange(existingInternalContentAuthors.Select(x => x.Id).ToList());
                }
            }
            else if (authors != null && authors.Count > 0)
            {
                authorsToAdd.AddRange(authors.Select(x => new InternalContentAuthor { InternalContentId = internalContentId, Author = x }));
            }
            if (authorsToDelete.Count > 0)
            {
                _internalContentUnitOfWork.InternalContentAuthorRepository.Delete(authorsToDelete);
            }
            if (authorsToAdd.Count > 0)
            {
                _internalContentUnitOfWork.InternalContentAuthorRepository.Add(authorsToAdd);
            }
        }

        /// <summary>
        /// Saves the keywords.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="keywords">The keywords.</param>
        /// <param name="isNewInternalContent">if set to <c>true</c> when request is for new internal content.</param>
        private void SaveKeywords(long internalContentId, ICollection<string> keywords, bool isNewInternalContent)
        {
            var keywordsToAdd = new List<InternalContentKeyword>();
            var keywordsToDelete = new List<long>();
            var existingInternalContentKeywords = isNewInternalContent ? null : _internalContentUnitOfWork.InternalContentKeywordRepository.GetKeywords(internalContentId);
            if (existingInternalContentKeywords != null && existingInternalContentKeywords.Count > 0 && keywords != null && keywords.Count > 0)
            {
                var unUsedExistingKeywordIds = existingInternalContentKeywords.Where(x => !keywords.Contains(x.Keyword)).Select(x => x.Id).ToList();
                if (unUsedExistingKeywordIds.Count > 0)
                {
                    keywordsToDelete.AddRange(unUsedExistingKeywordIds);
                }
                var newKeywords = keywords.Where(x => !existingInternalContentKeywords.Any(y => string.Equals(y.Keyword, x, StringComparison.Ordinal))).ToList();
                if (newKeywords.Count > 0)
                {
                    keywordsToAdd.AddRange(newKeywords.Select(x => new InternalContentKeyword { InternalContentId = internalContentId, Keyword = x.Trim() }));
                }
            }
            else if (existingInternalContentKeywords != null && existingInternalContentKeywords.Count > 0 && (keywords == null || keywords.Count == 0))
            {
                keywordsToDelete.AddRange(existingInternalContentKeywords.Select(x => x.Id));
            }
            else if (keywords != null && keywords.Count > 0)
            {
                keywordsToAdd.AddRange(keywords.Select(x => new InternalContentKeyword { InternalContentId = internalContentId, Keyword = x.Trim() }));
            }

            if (keywordsToDelete.Count > 0)
            {
                _internalContentUnitOfWork.InternalContentKeywordRepository.Delete(keywordsToDelete);
            }
            if (keywordsToAdd.Count > 0)
            {
                _internalContentUnitOfWork.InternalContentKeywordRepository.Add(keywordsToAdd);
            }
        }

        /// <summary>
        /// Saves the law areas.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="lawAreas">The law areas.</param>
        /// <param name="isNewInternalContent">if set to <c>true</c> when request is for new internal content.</param>
        private void SaveLawAreas(long internalContentId, ICollection<string> lawAreas, bool isNewInternalContent)
        {
            var lawAreasToAdd = new List<InternalContentLawArea>();
            var lawAreasToDelete = new List<long>();
            var existingInternalContentLawAreas = isNewInternalContent ? null : _internalContentUnitOfWork.InternalContentLawAreaRepository.GetLawAreas(internalContentId);
            if (existingInternalContentLawAreas != null && existingInternalContentLawAreas.Count > 0)
            {
                if (lawAreas != null && lawAreas.Count > 0)
                {
                    var missingLawAreaIds = existingInternalContentLawAreas.Where(x => !lawAreas.ContainsWithoutCase(x.LawArea)).Select(x => x.Id).ToList();
                    if (missingLawAreaIds.Count > 0)
                    {
                        lawAreasToDelete.AddRange(missingLawAreaIds);
                    }
                    var newLawAreas = lawAreas.Where(x => !existingInternalContentLawAreas.Any(y => string.Equals(y.LawArea, x, StringComparison.OrdinalIgnoreCase))).Select(x => x).ToList();
                    if (newLawAreas.Count > 0)
                    {
                        lawAreasToAdd.AddRange(newLawAreas.Select(x => new InternalContentLawArea { InternalContentId = internalContentId, LawArea = x }));
                    }
                }
                else
                {
                    lawAreasToDelete.AddRange(existingInternalContentLawAreas.Select(x => x.Id).ToList());
                }
            }
            else if (lawAreas != null && lawAreas.Count > 0)
            {
                lawAreasToAdd.AddRange(lawAreas.Select(x => new InternalContentLawArea { InternalContentId = internalContentId, LawArea = x }));
            }
            if (lawAreasToDelete.Count > 0)
            {
                _internalContentUnitOfWork.InternalContentLawAreaRepository.Delete(lawAreasToDelete);
            }
            if (lawAreasToAdd.Count > 0)
            {
                _internalContentUnitOfWork.InternalContentLawAreaRepository.Add(lawAreasToAdd);
            }
        }

        /// <summary>
        /// Sends the internal content XML.
        /// </summary>
        /// <param name="isNewInternalContent">if set to <c>true</c> [is new internal content].</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private string SendInternalContentXml(bool isNewInternalContent, SaveInternalContentRequest request)
        {
            var status = ResponseStatus.Fail;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                var xmlRequest = Mapper.Map<SaveInternalContentRequest, InternalContentXmlRequest>(request);
                if (xmlRequest != null)
                {
                    var userDetails = GetUserInformation(request.UserId);
                    if (userDetails != null)
                    {
                        xmlRequest.UserEmailAddress = userDetails.Email;
                        xmlRequest.CompanyName = userDetails.CompanyName;
                        xmlRequest.AccessCode = AccessCodeProvider.GetInternalContentAccessCode(request.CompanyId, SubSiteCode);
                        xmlRequest.Text = request.Text.RemoveHtml().ReplaceNewLine(" ");
                        try
                        {
                            var response = _internalContentHelper.SendXml(xmlRequest);                            
                            if (response != null)
                            {
                                status = response.Status;
                                if (string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) && string.Equals(request.Action, CrabActionType.Upload, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(response.DocumentId))
                                {
                                    _internalContentUnitOfWork.InternalContentRepository.UpdateInternalContentDocumentIdentifier(request.Id.Value, request.CompanyId, response.DocumentId);
                                }
                                _internalContentHelper.LogUserAction(request.CompanyId, request.UserId, !isNewInternalContent ? EventType.UpdatedInternalContentDocument : EventType.AddedInternalContentDocument, string.Format(CultureInfo.InvariantCulture, "[InternalContentId]:{0}", request.Id.Value));
                            }
                        }
                        catch (Exception ex)
                        {
                            ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "[KNOWHOW] Getting error while sending XML to crab request document ([ID]:{0}, [Error-Message]:{1}, [IsNewInternalContent]:{2}, [InternalContentId]: {3}", request.Id, ex.Message, isNewInternalContent, request.Id));
                            if (isNewInternalContent && string.Equals(request.FileOperation, FileOperation.Upload, StringComparison.OrdinalIgnoreCase) && request.IsFileUploaded && !string.IsNullOrWhiteSpace(request.FileLocation))
                            {
                                RemoveInternalContentAttachment(new DeleteInternalContentRequest { UserId = request.UserId, CompanyId = request.CompanyId, InternalContentId = request.Id.Value, PreventSyncFileInformation = true });
                                var isRemoved = _internalContentUnitOfWork.InternalContentRepository.Delete(request.Id.Value, request.CompanyId);
                                if (isRemoved)
                                {
                                    _internalContentHelper.LogUserAction(request.CompanyId, request.UserId, EventType.DeletedInternalContentDocument, string.Format(CultureInfo.InvariantCulture, "[InternalContentId]:{0}", request.Id));
                                }
                            }                            
                        }
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the user information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return application user information</returns>
        private AppUserDTO GetUserInformation(int userId)
        {
            return _internalContentUnitOfWork.AppUserRepository.GetUserDataById(userId);
        }

        #endregion
    }
}
