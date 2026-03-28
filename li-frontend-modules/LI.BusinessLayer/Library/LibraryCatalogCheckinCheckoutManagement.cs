using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Library;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog checking checkout Management class
    /// </summary>
    public class LibraryCatalogCheckInCheckoutManagement : BusinessBase, ILibraryCatalogCheckInCheckoutManagement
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
        public LibraryCatalogCheckInCheckoutManagement(string subSiteCode, ILibraryCatalogUnitOfWork libraryCatalogUnitOfWork, ILogger log, ISubSiteInformation subSiteInformation)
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
        /// Gets the and update the borrow status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of check in and check out of update status</returns>
        public LibraryCatalogBorrowResponse UpdateBorrowStatus(LibraryCatalogBorrowRequest request)
        {
            var response = new LibraryCatalogBorrowResponse { Status = ResponseStatus.NoAccess };
            if (request != null)
            {
                if (_libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.IsCheckIn(request.Id) && string.Equals(request.Action, LibraryCatalogBorrowAction.Checkout, StringComparison.OrdinalIgnoreCase) && _libraryCatalogUnitOfWork.AppUserRepository.IsValidUser(request.UserId, request.CompanyId))
                {
                    _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.UpdateBorrowStatus(request.Id, request.UserId);
                    var libraryCatalogInformation = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetCatalogInformationById(request.Id);
                    var responseData = Mapper.Map<LibraryCatalogInformationDTO, LibraryCatalogBorrowResponse>(libraryCatalogInformation);
                    var userName = _libraryCatalogUnitOfWork.AppUserRepository.GetUserName(libraryCatalogInformation.BorrowedByUserId ?? 0);
                    responseData.Status = ResponseStatus.Success;
                    responseData.IsBorrow = true;
                    responseData.UserName = userName;
                    LogCatalogEvent(new ApplicationUsageLog { DocumentId = request.DocumentId, ChangesMadeByUserId = request.LogOnUserId, UserId = request.UserId, CompanyId = request.CompanyId, EventId = EventType.LibraryCatalogCheckout });
                    return responseData;
                }
                else if (_libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.IsCheckout(request.Id, request.UserId) && !string.Equals(request.Action, LibraryCatalogBorrowAction.Checkout, StringComparison.OrdinalIgnoreCase) && _libraryCatalogUnitOfWork.AppUserRepository.IsValidUser(request.LogOnUserId, request.CompanyId))
                {
                    _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.UpdateBorrowStatus(request.Id, null);
                    var responseData = Mapper.Map<LibraryCatalogInformationDTO, LibraryCatalogBorrowResponse>(_libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetCatalogInformationById(request.Id));
                    responseData.Status = ResponseStatus.Success;
                    responseData.IsBorrow = false;
                    LogCatalogEvent(new ApplicationUsageLog { DocumentId = request.DocumentId, ChangesMadeByUserId = request.LogOnUserId, UserId = request.UserId, CompanyId = request.CompanyId, EventId = EventType.LibraryCatalogCheckIn });
                    return responseData;
                }
                return new LibraryCatalogBorrowResponse { Status = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.IsCheckoutBook(request.Id) ? ResponseStatus.Success : ResponseStatus.Invalid, Id = request.Id, BookIsTakenCurrentUser = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.BookIsTakenCurrentUser(request.Id, request.UserId) };
            }
            return response;
        }

        /// <summary>
        /// Updates the borrow status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void UpdateBorrowStatus(long id, int userId)
        {
            if (id > 0)
            {
                var libraryCatalogInformation = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetLibraryCatalogById(id);
                LogCatalogEvent(new ApplicationUsageLog { DocumentId = libraryCatalogInformation.DocumentId, ChangesMadeByUserId = userId, UserId = _libraryCatalogUnitOfWork.AppUserRepository.GetBorrowedByUserId(id), CompanyId = libraryCatalogInformation.CompanyId, EventId = EventType.LibraryCatalogCheckIn });
                _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.UpdateBorrowStatus(id, null);
            }
        }

        /// <summary>
        /// Gets the check in document identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return CheckIn documents Id
        /// </returns>
        public ICollection<string> GetCheckInDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            var checkInIds = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetCheckInDocumentIds(companyId, excludeDepotCatalogMaterial);
            return checkInIds.HasItem() ? checkInIds : new List<string> { Guid.NewGuid().ToString() };
        }

        /// <summary>
        /// Gets the checkout document identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkout documents Id
        /// </returns>
        public ICollection<string> GetCheckoutDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            _libraryCatalogUnitOfWork.LibraryCatalogRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var checkoutDocumentIds = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetCheckoutDocumentIds(companyId, excludeDepotCatalogMaterial);
            var checkoutDocuments = new List<string>();
            if (checkoutDocumentIds.HasData())
            {
                foreach (DataRow item in checkoutDocumentIds.Tables[0].Rows)
                {
                    if (item["DocumentId"] != DBNull.Value)
                    {
                        checkoutDocuments.Add(item.Field<string>("DocumentId"));
                    }
                }
            }
            return checkoutDocuments.HasItem() ? checkoutDocuments : new List<string> { Guid.NewGuid().ToString() };
        }

        /// <summary>
        /// Checks the in checkout.
        /// </summary>
        /// <param name="request">The request.</param>
        public void CheckInCheckout(LibraryCatalogCheckInCheckoutRequest request)
        {
            if (request != null)
            {
                var catalogInformation = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetLibraryCatalogById(request.LibraryCatalogInformationId);
                if (string.Equals(request.Action, LibraryCatalogBorrowAction.Checkout, StringComparison.OrdinalIgnoreCase) && _libraryCatalogUnitOfWork.AppUserRepository.IsValidUser(request.UserId, request.CompanyId))
                {
                    _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.UpdateBorrowStatus(request.LibraryCatalogInformationId, request.UserId);
                    LogCatalogEvent(new ApplicationUsageLog { DocumentId = catalogInformation.DocumentId, UserId = request.UserId, CompanyId = catalogInformation.CompanyId, EventId = EventType.LibraryCatalogCheckout, ChangesMadeByUserId = request.CurrentUserId });
                }
                else if (string.Equals(request.Action, LibraryCatalogBorrowAction.CheckIn, StringComparison.OrdinalIgnoreCase) && _libraryCatalogUnitOfWork.AppUserRepository.IsValidUser(request.CurrentUserId, request.CompanyId))
                {
                    _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.UpdateBorrowStatus(request.LibraryCatalogInformationId, null);
                    LogCatalogEvent(new ApplicationUsageLog { DocumentId = catalogInformation.DocumentId, UserId = request.UserId, CompanyId = catalogInformation.CompanyId, EventId = EventType.LibraryCatalogCheckIn, ChangesMadeByUserId = request.CurrentUserId });
                }
            }
        }

        /// <summary>
        /// Determines whether the specified identifier is checkout.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///   Get checkout id.
        /// </returns>
        public int GetCheckoutId(long id)
        {
            return _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetCheckoutId(id);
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


        #endregion
    }
}