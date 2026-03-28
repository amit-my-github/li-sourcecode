using AutoMapper;
using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Library.Request;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Library;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using LibraryCatalogUrl = LI.Model.BusinessModel.Library.LibraryCatalogUrl;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCatalogManagement" />
    public class LibraryCatalogManager : BusinessBase, ILibraryCatalogManager
    {
        #region Member variables

        /// <summary>
        /// The library catalog unit of work
        /// </summary>
        private readonly ILibraryCatalogUnitOfWork _libraryCatalogUnitOfWork;

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        /// <summary>
        /// The library catalog provider
        /// </summary>
        private readonly ILibraryCatalogProvider _libraryCatalogProvider;

        /// <summary>
        /// The library catalog helper
        /// </summary>
        private readonly ILibraryCatalogHelper _libraryCatalogHelper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCatalogUnitOfWork">The library catalog unit of work.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="libraryCatalogProvider">The library catalog provider.</param>
        /// <param name="libraryCatalogHelper">The library catalog helper.</param>
        public LibraryCatalogManager(string subSiteCode, ILibraryCatalogUnitOfWork libraryCatalogUnitOfWork, IIndexer indexer, ILibraryCatalogProvider libraryCatalogProvider, ILibraryCatalogHelper libraryCatalogHelper)
        {
            _libraryCatalogUnitOfWork = libraryCatalogUnitOfWork;
            _indexer = indexer;
            _libraryCatalogProvider = libraryCatalogProvider;
            _libraryCatalogHelper = libraryCatalogHelper;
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
            _indexer.SubSiteCode = subSiteCode;
            _libraryCatalogProvider.SubSiteCode = subSiteCode;
            _libraryCatalogHelper.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _indexer.UiCultureCode = uiCultureCode;
            _libraryCatalogProvider.UiCultureCode = uiCultureCode;
            _libraryCatalogHelper.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns operation status with id
        /// </returns>
        public LibraryCatalogSaveResponse Save(LibraryCatalogSaveRequest request)
        {
            var response = new LibraryCatalogSaveResponse { Status = ResponseStatus.NoAccess };
            if (request != null)
            {
                var catalogDetail = Mapper.Map<LibraryCatalogSaveRequest, LibraryCatalog>(request);
                var newCatalog = false;
                if (request.Id.HasValue && request.Id.Value > 0)
                {
                    catalogDetail.Id = request.Id.Value;
                    if (!_libraryCatalogUnitOfWork.LibraryCatalogRepository.Update(catalogDetail))
                    {
                        return response;
                    }
                }
                else
                {
                    catalogDetail.AddedBy = request.ActionByUserId;
                    var id = _libraryCatalogUnitOfWork.LibraryCatalogRepository.Add(catalogDetail);
                    if (id.HasValue)
                    {
                        catalogDetail.Id = id.Value;
                    }
                    newCatalog = true;
                }
                if (catalogDetail.Id > 0)
                {
                    if (!string.IsNullOrWhiteSpace(catalogDetail.CoverImageFile))
                    {
                        _libraryCatalogUnitOfWork.LibraryCatalogRepository.UpdateCoverImage(catalogDetail);
                    }
                    SaveAuthors(catalogDetail.Id, request.Authors, newCatalog);
                    SaveKeywords(request.Keywords.Where(x => !string.IsNullOrWhiteSpace(x.Trim())).ToList(), catalogDetail.Id, newCatalog);
                    SaveUrls(request.LibraryCatalogUrls, catalogDetail.Id, newCatalog);
                    SaveLawAreas(catalogDetail.Id, request.LawAreas, newCatalog);
                    SaveTopics(catalogDetail.Id, request.Topics, newCatalog);
                    _libraryCatalogUnitOfWork.LibraryCatalogLogRepository.Add(new LibraryCatalogLog
                    {
                        LibraryCatalogId = catalogDetail.Id,
                        Action = request.Action,
                        ActionByUserId = request.ActionByUserId,
                        ActionOn = DateTime.Now
                    });
                    response.CatalogId = catalogDetail.Id;
                    response.AccessCode = AccessCodeProvider.GetLibraryCatalogAccessCode(request.CompanyId, SubSiteCode);
                    response.DocumentUrl = GetLibraryCatalogUrl(catalogDetail.Id, SubSiteCode);
                    _libraryCatalogHelper.UploadDocument(response, request);
                }
            }
            return response;
        }

        /// <summary>
        /// Saves the library catalog information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library catalog information save response
        /// </returns>
        public LibraryCatalogInformationSaveResponse SaveLibraryCatalogInformation(LibraryCatalogInformationSaveRequest request)
        {
            var response = new LibraryCatalogInformationSaveResponse { Status = ResponseStatus.NotFound };
            if (request != null && request.CatalogId > 0)
            {
                if (request.LibraryCatalogInformation != null && request.LibraryCatalogInformation.Count > 0)
                {
                    _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var libraryCatalogInformationToAdd = request.LibraryCatalogInformation.Where(x => !(x.Id.HasValue && x.Id.Value > 0)).ToList();
                    var libraryCatalogInformationToUpdate = request.LibraryCatalogInformation.Where(x => x.Id.HasValue && x.Id.Value > 0).ToList();
                    var existingIds = libraryCatalogInformationToUpdate.Where(x => x.Id.HasValue).Select(x => x.Id.Value).ToList();
                    _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.Delete(request.CatalogId, existingIds);
                    if (libraryCatalogInformationToUpdate.Count > 0)
                    {
                        foreach (var item in libraryCatalogInformationToUpdate)
                        {
                            _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.Update(new Data.Entity.LibraryCatalogInformation
                            {
                                Id = item.Id ?? 0,
                                LibraryCatalogId = request.CatalogId,
                                PlaceCode = item.PlaceCode,
                                Material = item.Material,
                                Location = item.Location,
                                BookCode = !string.IsNullOrWhiteSpace(item.BookCode) ? item.BookCode.Trim() : item.BookCode,
                                DateModified = DateTime.Now,
                                ModifiedByUserId = request.ModifiedByUserId,
                                Place = item.Place,
                                Depot = item.Depot
                            });
                        }
                    }
                    if (libraryCatalogInformationToAdd.Count > 0)
                    {
                        var autoFillBookCodeSettings = _libraryCatalogUnitOfWork.AppUserRepository.GetAutoFillBookCodeSettings(request.ModifiedByUserId);
                        foreach (var catalogInformation in libraryCatalogInformationToAdd)
                        {
                            if (autoFillBookCodeSettings != null && autoFillBookCodeSettings.IsAllowToGenerateAutomaticBookCode)
                            {
                                catalogInformation.BookCode = GetAutoGeneratedBookCodeValue(autoFillBookCodeSettings);
                            }
                            var libraryCatalogInformation = new Data.Entity.LibraryCatalogInformation
                            {
                                BookCode = catalogInformation.BookCode?.Trim(),
                                LibraryCatalogId = request.CatalogId,
                                PlaceCode = catalogInformation.PlaceCode,
                                Material = catalogInformation.Material,
                                Location = catalogInformation.Location,
                                DateAdded = DateTime.Now,
                                ModifiedByUserId = request.ModifiedByUserId,
                                Place = catalogInformation.Place,
                                Depot = catalogInformation.Depot
                            };
                            _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.Add(libraryCatalogInformation);
                        }
                    }
                }
                else
                {
                    _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.Delete(request.CatalogId, null);
                }
                response.Status = ResponseStatus.Success;
            }
            return response;
        }

        /// <summary>
        /// Sends the crab request.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendCrabRequest(LibraryCatalogCrabRequest request)
        {
            var catalog = _libraryCatalogProvider.GetLibraryCatalog(request.CatalogId, request.CompanyId);
            if (catalog != null)
            {
                var separator = string.IsNullOrWhiteSpace(catalog.OtherPublisher) || string.IsNullOrWhiteSpace(catalog.Annotation) ? string.Empty : "; ";
                var libraryCatalogUploadRequest = new LibraryCatalogUploadRequest
                {
                    CatalogId = catalog.Id,
                    CompanyId = request.CompanyId,
                    UserId = request.UserId,
                    CompanyName = request.CompanyName,
                    UserEmail = request.UserEmail,
                    AccessCode = AccessCodeProvider.GetLibraryCatalogAccessCode(request.CompanyId, SubSiteCode),
                    DocumentId = catalog.DocumentId,
                    UniqueId = catalog.UniqueId,
                    Title = catalog.Title,
                    Edition = catalog.Edition,
                    PublicationDate = catalog.PublicationDate,
                    Isbn = catalog.Isbn,
                    Publisher = catalog.Publisher,
                    DocumentType = catalog.DocumentType,
                    Action = LibraryCatalogOperation.Update,
                    Url = GetLibraryCatalogUrl(catalog.Id, SubSiteCode),
                    SeriesName = catalog.SeriesName,
                    PublicationNumber = catalog.PublicationNumber,
                    IssueYear = catalog.IssueYear,
                    SearchTerms = string.Join(separator, catalog.OtherPublisher, catalog.Annotation),
                    FileLocation = catalog.FileLocation,
                    BookCode = catalog.BookCode
                };
                if (catalog.Authors != null && catalog.Authors.Count > 0)
                {
                    libraryCatalogUploadRequest.Authors.AddRange(catalog.Authors);
                }
                if (catalog.Keywords != null && catalog.Keywords.Count > 0)
                {
                    libraryCatalogUploadRequest.Keywords.AddRange(catalog.Keywords);
                }
                if (!string.IsNullOrWhiteSpace(catalog.Summary))
                {
                    libraryCatalogUploadRequest.Summary = catalog.Summary.RemoveHtml().ReplaceNewLine(" ");
                }
                if (catalog.LawAreas != null && catalog.LawAreas.Count > 0)
                {
                    libraryCatalogUploadRequest.LawAreas.AddRange(catalog.LawAreas);
                }
                if (catalog.Topics != null && catalog.Topics.Count > 0)
                {
                    libraryCatalogUploadRequest.Topics.AddRange(catalog.Topics);
                }
                _libraryCatalogHelper.SendCrabRequest(libraryCatalogUploadRequest);
            }
        }

        /// <summary>
        /// Deletes the specified catalogs.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns list of document ids
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<string> Delete(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            var documentIds = new List<string>();
            if (deleteCatalogsRequest != null && deleteCatalogsRequest.DocumentIds.HasItem() && deleteCatalogsRequest.UserId > 0)
            {
                documentIds.AddRange(deleteCatalogsRequest.DocumentIds);
                var companyId = _libraryCatalogUnitOfWork.AppUserRepository.GetCompanyId(deleteCatalogsRequest.UserId) ?? 0;
                if (companyId > 0)
                {
                    foreach (var documentId in deleteCatalogsRequest.DocumentIds)
                    {
                        var catalogDetails = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogDetailsByDocumentId(documentId, companyId);
                        if (catalogDetails != null)
                        {
                            try
                            {
                                if (!string.IsNullOrWhiteSpace(catalogDetails.FileLocation))
                                {
                                    _libraryCatalogHelper.DeleteFile(new RemoveFileRequest { CompanyId = companyId, FileLocation = catalogDetails.FileLocation });
                                }
                            }
                            catch (Exception ex)
                            {
                                documentIds.Remove(documentId);
                                ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Error while removing catalog associated file. [FileLocation]: {0} [DocumentId]: {1} [Error]: {2}", catalogDetails.FileLocation, documentId, ex));
                            }
                        }
                    }
                    if (documentIds.HasItem())
                    {
                        var status = _indexer.PostData(LibraryCatalogOperation.Delete, documentIds, deleteCatalogsRequest.CompanyName);
                        if (!string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                        {
                            documentIds.Clear();
                        }
                    }
                }
            }
            return documentIds;
        }

        /// <summary>
        /// Removes the catalog documents.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        public void RemoveCatalogDocuments(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            if (deleteCatalogsRequest != null && deleteCatalogsRequest.DocumentIds.HasItem() && deleteCatalogsRequest.UserId > 0)
            {
                var companyId = _libraryCatalogUnitOfWork.AppUserRepository.GetCompanyId(deleteCatalogsRequest.UserId) ?? 0;
                if (companyId > 0)
                {
                    foreach (var documentId in deleteCatalogsRequest.DocumentIds)
                    {
                        var catalogDetails = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogDetailsByDocumentId(documentId, companyId);
                        if (catalogDetails != null)
                        {
                            _libraryCatalogUnitOfWork.LibraryCatalogRepository.DeleteByDocumentId(documentId, companyId);
                            LogDeletedCatalog(deleteCatalogsRequest.UserId, catalogDetails.Id);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if file has been removed; Otherwise, false.
        /// </returns>
        public bool RemoveFile(RemoveFileRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FileLocation)) return false;
            var isFileRemoved = false;
            try
            {
                var isDeleted = _libraryCatalogHelper.DeleteFile(request);
                if (isDeleted)
                {
                    _libraryCatalogUnitOfWork.LibraryCatalogRepository.RemoveFile(new LibraryCatalog { Id = request.CatalogId, CompanyId = request.CompanyId });
                    isFileRemoved = true;
                }
                return isFileRemoved;
            }
            catch (Exception ex)
            {
                ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Error while removing catalog associated file. [FileLocation]: {0} [Error]: {1}", request.FileLocation, ex));
                throw;
            }
        }

        /// <summary>
        /// Saves the authors.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="authors">The authors.</param>
        /// <param name="newCatalog">if set to <c>true</c> then new catalog.</param>
        private void SaveAuthors(long catalogId, ICollection<string> authors, bool newCatalog)
        {
            var authorsToAdd = new List<LibraryCatalogAuthor>();
            var authorsToDelete = new List<long>();
            var libraryCatalogAuthors = newCatalog ? null : _libraryCatalogUnitOfWork.LibraryCatalogAuthorRepository.GetAuthors(catalogId);
            if (libraryCatalogAuthors != null && libraryCatalogAuthors.Count > 0)
            {
                if (authors != null && authors.Count > 0)
                {
                    var missingAuthors = libraryCatalogAuthors.Where(x => !authors.Contains(x.Author)).Select(x => x.Id).ToList();
                    if (missingAuthors.Count > 0)
                    {
                        authorsToDelete.AddRange(missingAuthors);
                    }
                    var newAuthors = authors.Where(x => !libraryCatalogAuthors.Any(y => string.Equals(y.Author, x, StringComparison.Ordinal))).Select(x => x).ToList();
                    if (newAuthors.Count > 0)
                    {
                        authorsToAdd.AddRange(newAuthors.Select(x => new LibraryCatalogAuthor { LibraryCatalogId = catalogId, Author = x }));
                    }
                }
                else
                {
                    authorsToDelete.AddRange(libraryCatalogAuthors.Select(x => x.Id).ToList());
                }
            }
            else if (authors != null && authors.Count > 0)
            {
                authorsToAdd.AddRange(authors.Select(x => new LibraryCatalogAuthor { LibraryCatalogId = catalogId, Author = x }));
            }
            if (authorsToDelete.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogAuthorRepository.Delete(authorsToDelete);
            }
            if (authorsToAdd.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogAuthorRepository.Add(authorsToAdd);
            }
        }

        /// <summary>
        /// Saves the keywords.
        /// </summary>
        /// <param name="keywords">The keywords.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="isNewCatalog">if set to <c>true</c> it is for new catalog.</param>
        private void SaveKeywords(ICollection<string> keywords, long catalogId, bool isNewCatalog)
        {
            var keywordsToAdd = new List<LibraryCatalogKeyword>();
            var keywordsToDelete = new List<long>();
            var existingLibraryCatalogKeywords = isNewCatalog ? null : _libraryCatalogUnitOfWork.LibraryCatalogKeywordRepository.GetKeywords(catalogId);
            if (existingLibraryCatalogKeywords != null && existingLibraryCatalogKeywords.Count > 0 && keywords != null && keywords.Count > 0)
            {
                var unUsedExistingKeywordIds = existingLibraryCatalogKeywords.Where(x => !keywords.Contains(x.Keyword)).Select(x => x.Id).ToList();
                if (unUsedExistingKeywordIds.Count > 0)
                {
                    keywordsToDelete.AddRange(unUsedExistingKeywordIds);
                }
                var newKeywords = keywords.Where(x => !existingLibraryCatalogKeywords.Any(y => string.Equals(y.Keyword, x, StringComparison.Ordinal))).ToList();
                if (newKeywords.Count > 0)
                {
                    keywordsToAdd.AddRange(newKeywords.Select(x => new LibraryCatalogKeyword { LibraryCatalogId = catalogId, Keyword = x.Trim() }));
                }
            }
            else if (existingLibraryCatalogKeywords != null && existingLibraryCatalogKeywords.Count > 0 && (keywords == null || keywords.Count == 0))
            {
                keywordsToDelete.AddRange(existingLibraryCatalogKeywords.Select(x => x.Id));
            }
            else if (keywords != null && keywords.Count > 0)
            {
                keywordsToAdd.AddRange(keywords.Select(x => new LibraryCatalogKeyword { LibraryCatalogId = catalogId, Keyword = x.Trim() }));
            }

            if (keywordsToDelete.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogKeywordRepository.Delete(keywordsToDelete);
            }
            if (keywordsToAdd.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogKeywordRepository.Add(keywordsToAdd);
            }
        }

        /// <summary>
        /// Saves the urls.
        /// </summary>
        /// <param name="urlMetadata">The URL metadata.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="isNewCatalog">if set to <c>true</c> [is new catalog].</param>
        private void SaveUrls(ICollection<LibraryCatalogUrl> urlMetadata, long catalogId, bool isNewCatalog)
        {
            var urlInfoToAdd = new List<Data.Entity.LibraryCatalogUrl>();
            var urlInfoToDelete = new List<long>();
            CleanupLibraryCatalogUrl(urlMetadata);
            var verifiedExistingUrlData = UpdateUrlData(urlMetadata, catalogId, isNewCatalog, urlInfoToDelete, urlInfoToAdd);
            if (!verifiedExistingUrlData && urlMetadata != null && urlMetadata.Count > 0)
            {
                urlInfoToAdd.AddRange(urlMetadata.Select(x => new Data.Entity.LibraryCatalogUrl { LibraryCatalogId = catalogId, Title = x.Title, Url = x.Url }));
            }
            if (urlInfoToDelete.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogUrlRepository.Delete(urlInfoToDelete);
            }
            if (urlInfoToAdd.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogUrlRepository.Add(urlInfoToAdd);
            }
        }

        /// <summary>
        /// Updates the URL data.
        /// </summary>
        /// <param name="urlMetadata">The URL metadata.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="isNewCatalog">if set to <c>true</c> [is new catalog].</param>
        /// <param name="urlInfoToDelete">The URL information to delete.</param>
        /// <param name="urlInfoToAdd">The URL information to add.</param>
        /// <returns>
        /// Returns update status.
        /// </returns>
        private bool UpdateUrlData(ICollection<LibraryCatalogUrl> urlMetadata, long catalogId, bool isNewCatalog, List<long> urlInfoToDelete, List<Data.Entity.LibraryCatalogUrl> urlInfoToAdd)
        {
            var verifiedExistingUrlData = false;
            var existingUrlInformationOfCatalog = isNewCatalog ? null : _libraryCatalogUnitOfWork.LibraryCatalogUrlRepository.GetUrls(catalogId);
            if (existingUrlInformationOfCatalog != null && existingUrlInformationOfCatalog.Count > 0)
            {
                verifiedExistingUrlData = true;
                if (urlMetadata != null && urlMetadata.Count > 0)
                {
                    var unUsedUrlInformationOfCatalogIds = existingUrlInformationOfCatalog.Where(x => !urlMetadata.Any(y => string.Equals(y.Title, x.Title, StringComparison.Ordinal) && string.Equals(y.Url, x.Url, StringComparison.Ordinal))).Select(x => x.Id).ToList();
                    if (unUsedUrlInformationOfCatalogIds.Count > 0)
                    {
                        urlInfoToDelete.AddRange(unUsedUrlInformationOfCatalogIds);
                        existingUrlInformationOfCatalog = existingUrlInformationOfCatalog.Where(x => !unUsedUrlInformationOfCatalogIds.Contains(x.Id)).ToList();
                    }

                    var newUrlInformation = urlMetadata.Where(x => !existingUrlInformationOfCatalog.Any(y => string.Equals(y.Title, x.Title, StringComparison.Ordinal) && string.Equals(y.Url, x.Url, StringComparison.Ordinal))).ToList();
                    if (newUrlInformation.Count > 0)
                    {
                        urlInfoToAdd.AddRange(newUrlInformation.Select(x => new Data.Entity.LibraryCatalogUrl { LibraryCatalogId = catalogId, Title = x.Title, Url = x.Url }));
                    }
                }
                else if (urlMetadata == null || urlMetadata.Count == 0)
                {
                    urlInfoToDelete.AddRange(existingUrlInformationOfCatalog.Select(x => x.Id));
                }
            }
            return verifiedExistingUrlData;
        }

        /// <summary>
        /// Cleanups the library catalog URL.
        /// </summary>
        /// <param name="urlMetadata">The URL metadata.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private static void CleanupLibraryCatalogUrl(ICollection<LibraryCatalogUrl> urlMetadata)
        {
            if (urlMetadata != null && urlMetadata.Count > 0)
            {
                var finalUrlMetadata = urlMetadata.Where(x => !string.IsNullOrWhiteSpace(x.Url)).ToList();
                urlMetadata.Clear();
                if (finalUrlMetadata.Count > 0)
                {
                    urlMetadata.AddRange(finalUrlMetadata);
                }
            }
        }

        /// <summary>
        /// Gets the library catalog URL.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns library catalog URL
        /// </returns>
        private static string GetLibraryCatalogUrl(long catalogId, string subSiteCode)
        {
            var template = ApplicationConfigurationManager.GetKey(ConfigKeys.DocumentUrlTemplateLibraryCatalog, subSiteCode, string.Empty);
            return Regex.Replace(template, "@ID@", catalogId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Saves the law areas.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="lawAreas">The law areas.</param>
        /// <param name="newCatalog">if set to <c>true</c> then new catalog.</param>
        private void SaveLawAreas(long catalogId, ICollection<string> lawAreas, bool newCatalog)
        {
            var lawAreasToAdd = new List<LibraryCatalogLawArea>();
            var lawAreasToDelete = new List<long>();
            var libraryCatalogLawAreas = newCatalog ? null : _libraryCatalogUnitOfWork.LibraryCatalogLawAreaRepository.GetLawAreas(catalogId);
            if (libraryCatalogLawAreas != null && libraryCatalogLawAreas.Count > 0)
            {
                if (lawAreas != null && lawAreas.Count > 0)
                {
                    var missingLawAreaIds = libraryCatalogLawAreas.Where(x => !lawAreas.ContainsWithoutCase(x.LawArea)).Select(x => x.Id).ToList();
                    if (missingLawAreaIds.Count > 0)
                    {
                        lawAreasToDelete.AddRange(missingLawAreaIds);
                    }
                    var newLawAreas = lawAreas.Where(x => !libraryCatalogLawAreas.Any(y => string.Equals(y.LawArea, x, StringComparison.OrdinalIgnoreCase))).Select(x => x).ToList();
                    if (newLawAreas.Count > 0)
                    {
                        lawAreasToAdd.AddRange(newLawAreas.Select(x => new LibraryCatalogLawArea { LibraryCatalogId = catalogId, LawArea = x }));
                    }
                }
                else
                {
                    lawAreasToDelete.AddRange(libraryCatalogLawAreas.Select(x => x.Id).ToList());
                }
            }
            else if (lawAreas != null && lawAreas.Count > 0)
            {
                lawAreasToAdd.AddRange(lawAreas.Select(x => new LibraryCatalogLawArea { LibraryCatalogId = catalogId, LawArea = x }));
            }
            if (lawAreasToDelete.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogLawAreaRepository.Delete(lawAreasToDelete);
            }
            if (lawAreasToAdd.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogLawAreaRepository.Add(lawAreasToAdd);
            }
        }

        /// <summary>
        /// Saves the topics.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="topics">The topics.</param>
        /// <param name="newCatalog">if set to <c>true</c> then new catalog.</param>
        private void SaveTopics(long catalogId, ICollection<string> topics, bool newCatalog)
        {
            var topicsToAdd = new List<LibraryCatalogTopicMapping>();
            var topicsToDelete = new List<long>();
            var libraryCatalogTopics = newCatalog ? null : _libraryCatalogUnitOfWork.LibraryCatalogTopicRepository.GetTopics(catalogId);
            if (libraryCatalogTopics != null && libraryCatalogTopics.Count > 0)
            {
                if (topics != null && topics.Count > 0)
                {
                    var missingTopicIds = libraryCatalogTopics.Where(x => !topics.ContainsWithoutCase(x.Topic)).Select(x => x.Id).ToList();
                    if (missingTopicIds.Count > 0)
                    {
                        topicsToDelete.AddRange(missingTopicIds);
                    }
                    var newTopics = topics.Where(x => !libraryCatalogTopics.Any(y => string.Equals(y.Topic, x, StringComparison.OrdinalIgnoreCase))).Select(x => x).ToList();
                    if (newTopics.Count > 0)
                    {
                        topicsToAdd.AddRange(newTopics.Select(x => new LibraryCatalogTopicMapping { LibraryCatalogId = catalogId, Topic = x }));
                    }
                }
                else
                {
                    topicsToDelete.AddRange(libraryCatalogTopics.Select(x => x.Id).ToList());
                }
            }
            else if (topics != null && topics.Count > 0)
            {
                topicsToAdd.AddRange(topics.Select(x => new LibraryCatalogTopicMapping { LibraryCatalogId = catalogId, Topic = x }));
            }
            if (topicsToDelete.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogTopicRepository.Delete(topicsToDelete);
            }
            if (topicsToAdd.Count > 0)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogTopicRepository.Add(topicsToAdd);
            }
        }

        /// <summary>
        /// Gets the book code value.
        /// </summary>
        /// <param name="autoFillBookCodeSettings">The automatic fill book code settings.</param>
        /// <returns>
        /// Returns book code value
        /// </returns>
        private string GetAutoGeneratedBookCodeValue(AppUserDTO autoFillBookCodeSettings)
        {
            var bookCode = "1";
            var bookCodeStartValue = autoFillBookCodeSettings.BookCodeStartValue ?? 0;
            var maximumBookCode = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetMaximumBookCode(autoFillBookCodeSettings.CompID);
            if (maximumBookCode.HasValue && maximumBookCode.Value >= bookCodeStartValue)
            {
                bookCode = (maximumBookCode + 1).ToString();
            }
            else if (bookCodeStartValue > 0)
            {
                bookCode = bookCodeStartValue.ToString(CultureInfo.InvariantCulture);
            }
            return bookCode;
        }

        /// <summary>
        /// Logs the deleted catalog.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        private void LogDeletedCatalog(int userId, long catalogId)
        {
            _libraryCatalogUnitOfWork.LibraryCatalogLogRepository.Add(new LibraryCatalogLog
            {
                LibraryCatalogId = catalogId,
                Action = LibraryCatalogOperation.Delete,
                ActionByUserId = userId,
                ActionOn = DateTime.Now
            });
        }

        #endregion
    }
}
