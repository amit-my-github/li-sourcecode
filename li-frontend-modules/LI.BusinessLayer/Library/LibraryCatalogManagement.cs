using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCatalogManagement" />
    public class LibraryCatalogManagement : BusinessBase, ILibraryCatalogManagement
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The library catalog unit of work
        /// </summary>
        private readonly ILibraryCatalogUnitOfWork _libraryCatalogUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCatalogUnitOfWork">The library catalog unit of work.</param>
        /// <param name="log">The log.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public LibraryCatalogManagement(string subSiteCode, ILibraryCatalogUnitOfWork libraryCatalogUnitOfWork, ILogger log, ISubSiteInformation subSiteInformation)
        {
            _libraryCatalogUnitOfWork = libraryCatalogUnitOfWork;
            _log = log;
            _subSiteInformation = subSiteInformation;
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
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the document catalog detail.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Return document catalog details</returns>
        public LibraryCatalogDocumentResponse GetCatalogDocumentDetails(string documentId, int companyId, int userId)
        {
            var libraryCatalog = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogByDocumentId(documentId, companyId);
            var documentCatalogResponse = new LibraryCatalogDocumentResponse();
            if (libraryCatalog != null)
            {
                SetCatalogResponse(documentCatalogResponse, libraryCatalog.Id);
                documentCatalogResponse.LibraryCatalog = Mapper.Map<LibraryCatalogDTO, LibraryCatalogDocument>(libraryCatalog);
                _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var libraryCatalogInformation = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetLibraryCatalogInformation(documentId, companyId);
                if (libraryCatalogInformation.Count > 0)
                {
                    foreach (var item in libraryCatalogInformation)
                    {
                        var documentCatalogInformation = new LibraryCatalogDocumentInformation { Id = item.Id, BorrowedOn = item.BorrowedOn, BookCode = item.BookCode, LibraryCatalogId = item.LibraryCatalogId, Material = item.Material, Location = item.Location, Place = item.Place, Depot = item.Depot, PlaceCode = item.PlaceCode, BorrowedByUserId = item.BorrowedByUserId, Email = item.BorrowedByUserId > 0 ? _libraryCatalogUnitOfWork.AppUserRepository.GetUserEmail(item.BorrowedByUserId ?? 0) : string.Empty, UserName = item.BorrowedByUserId > 0 ? _libraryCatalogUnitOfWork.AppUserRepository.GetUserName(item.BorrowedByUserId ?? 0) : string.Empty };
                        documentCatalogResponse.LibraryCatalogInformation.Add(documentCatalogInformation);
                    }
                }
            }
            var userDetail = _libraryCatalogUnitOfWork.AppUserRepository.GetBasicInformation(userId);
            var catalogLog = new ApplicationUsageLog
            {
                DocumentId = documentId,
                CompanyId = companyId,
                EventId = EventType.LibraryCatalog,
                UserId = userId,
                Publisher = libraryCatalog?.Publisher,
                Department = userDetail?.Department,
                FunctionArea = userDetail?.FunctionArea,
                IsUserDataSet = true
            };
            LogCatalogEvent(catalogLog);
            return documentCatalogResponse;
        }

        /// <summary>
        /// Removes the cover image.
        /// </summary>
        /// <param name="request">The request.</param>
        public void RemoveCoverImage(RemoveCoverImageRequest request)
        {
            if (request != null)
            {
                _libraryCatalogUnitOfWork.LibraryCatalogRepository.UpdateCoverImage(new LibraryCatalog { Id = request.CatalogId, CompanyId = request.CompanyId, CoverImageFile = string.Empty });
            }
        }

        /// <summary>
        /// Gets the duplicate book code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return duplicate book code data</returns>
        public LibraryCatalogInformationSaveResponse GetDuplicateBookCode(LibraryCatalogBookCodeValidationRequest request)
        {
            var response = new LibraryCatalogInformationSaveResponse { Status = ResponseStatus.NotFound };
            if (request != null)
            {
                var bookCodes = request.LibraryBookCodeInformation.Select(x => x.BookCode).ToList();
                var catalogIds = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogsIds(request.LibraryCatalogId, request.CompanyId);
                var bookCode = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetDuplicateBookCodes(request.CompanyId, request.LibraryCatalogId, bookCodes, catalogIds);
                if (bookCode != null && bookCode.Count > 0)
                {
                    response.Status = ResponseStatus.InError;
                    response.DuplicateBookCode = bookCode;
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the catalog information by book code.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return book code detail</returns>
        public LibraryCatalogSearchInformation GetCatalogInformationByBookCode(string bookCode, int companyId)
        {
            var bookSearchDetail = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetLibraryCatalogInformationByBookCode(!string.IsNullOrWhiteSpace(bookCode) ? bookCode.Trim() : bookCode, companyId);
            var catalogDetail = Mapper.Map<LibraryCatalogInformationDTO, LibraryCatalogSearchInformation>(bookSearchDetail);
            if (catalogDetail?.BorrowedByUserId != null)
            {
                catalogDetail.UserName = _libraryCatalogUnitOfWork.AppUserRepository.GetUserName(catalogDetail.BorrowedByUserId ?? 0) + " - " + _libraryCatalogUnitOfWork.AppUserRepository.GetUserEmail(catalogDetail.BorrowedByUserId ?? 0);
            }
            return catalogDetail;
        }

        /// <summary>
        /// Gets the user automatic complete list for catalog.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return user auto  complete list</returns>
        public ICollection<LibraryCatalogAutoCompleteData> GetUserAutoCompleteListForCatalog(string searchText, int companyId)
        {
            var responseItems = new List<LibraryCatalogAutoCompleteData>();
            _libraryCatalogUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var autoCompleteData = _libraryCatalogUnitOfWork.AppUserRepository.GetAppUserAutoCompleteListForCatalog(searchText, companyId);
            if (autoCompleteData.HasData())
            {
                responseItems.AddRange(autoCompleteData.Tables[0].AsEnumerable().Select(item => new LibraryCatalogAutoCompleteData { UserName = item.Field<string>("FullName"), UserId = Convert.ToString(item.Field<int>("UserID"), CultureInfo.InvariantCulture) }));
            }
            return responseItems;
        }

        /// <summary>
        /// Logs the catalog event.
        /// </summary>
        /// <param name="log">The log.</param>
        private void LogCatalogEvent(ApplicationUsageLog log)
        {
            var logRequestData = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = log.EventId,
                DocumentId = log.DocumentId,
                UserId = log.UserId,
                CompanyId = log.CompanyId,
                IsUserDataSet = log.IsUserDataSet,
                ChangesMade = log.ChangesMade,
                ChangesMadeByUserId = log.ChangesMadeByUserId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                FunctionArea = log.FunctionArea,
                Department = log.Department,
                Publisher = log.Publisher,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Sets the catalog response.
        /// </summary>
        /// <param name="documentCatalogResponse">The document catalog response.</param>
        /// <param name="catalogId">The catalog identifier.</param>
        private void SetCatalogResponse(LibraryCatalogDocumentResponse documentCatalogResponse, long catalogId)
        {
            var urls = _libraryCatalogUnitOfWork.LibraryCatalogUrlRepository.GetUrls(catalogId);
            documentCatalogResponse.Authors.AddRange(_libraryCatalogUnitOfWork.LibraryCatalogAuthorRepository.GetAuthors(catalogId).Select(x => x.Author).ToList());
            documentCatalogResponse.Keywords.AddRange(_libraryCatalogUnitOfWork.LibraryCatalogKeywordRepository.GetKeywords(catalogId).Select(x => x.Keyword).ToList());
            documentCatalogResponse.Urls.AddRange(urls.Select(x => new LibraryCatalogUrlInformation { Title = x.Title, Url = x.Url }).ToList());
            documentCatalogResponse.LawAreas.AddRange(_libraryCatalogUnitOfWork.LibraryCatalogLawAreaRepository.GetLawAreas(catalogId).Select(x => x.LawArea).ToList());
            documentCatalogResponse.Topics.AddRange(_libraryCatalogUnitOfWork.LibraryCatalogTopicRepository.GetTopics(catalogId).Select(x => x.Topic).ToList());
        }

        #endregion
    }
}
