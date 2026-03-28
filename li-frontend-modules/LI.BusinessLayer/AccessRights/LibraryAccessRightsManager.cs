using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessRights;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using BookContract = LI.Model.BusinessModel.AccessRights.BookContract;
using BookLicense = LI.Data.Entity.BookLicense;
using EventType = LI.Core.Common.Constants.EventType;
using LibraryCredit = LI.Data.Entity.LibraryCredit;

namespace LI.BusinessLayer.AccessRights
{

    /// <summary>
    /// Library access rights manager class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class LibraryAccessRightsManager : BusinessBase, ILibraryAccessRightsManager
    {
        #region Member variables

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The _authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The logeer
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The batch size
        /// </summary>
        private const int BatchSize = 30;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryAccessRightsManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="log">The log.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public LibraryAccessRightsManager(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, ILogger log, IAuthorizer authorizer, IAccessCodeCache accessCodeCache, ISubSiteInformation subSiteInformation)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _log = log;
            _authorizer = authorizer;
            _accessCodeCache = accessCodeCache;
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
            _authorizer.SubSiteCode = subSiteCode;
            _accessCodeCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
            _accessCodeCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the digibieb access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveDigibiebAccessCodes(SaveCompanyAccessRightRequest requestData)
        {
            if (requestData == null) return AccessRightResponseStatus.UnSuccess;
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            if (!_authorizer.AuthorizeAdminAccess(requestData.CompanyAdminId, requestData.CompanyId))
            {
                return AccessRightResponseStatus.NoAccess;
            }
            SaveCodes(requestData);
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Saves the access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveAccessCodes(SaveCompanyAccessRightRequest requestData)
        {
            if (requestData == null) return AccessRightResponseStatus.UnSuccess;
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            SaveCodes(requestData);
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Removes the library book access.
        /// </summary>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="saveCompanyAccessRightRequest">The save company access right request.</param>
        /// <param name="subSite">The sub site.</param>
        /// <returns>
        /// Returns status of removing library book access
        /// </returns>
        public string RemoveLibraryBookAccess(ICollection<CompanyAccessCode> companyAccessCodes, SaveCompanyAccessRightRequest saveCompanyAccessRightRequest, CompanySiteAccessDTO subSite)
        {
            var status = AccessRightResponseStatus.UnSuccess;
            if (companyAccessCodes != null && companyAccessCodes.Count > 0 && saveCompanyAccessRightRequest != null && subSite != null)
            {
                _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                var publicationChanges = GetAccessCodesChanges(null, null, companyAccessCodes, null);
                if (publicationChanges.HasItem())
                {
                    saveCompanyAccessRightRequest.CustomerCompanyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(saveCompanyAccessRightRequest.CompanyId);
                    var companyAdmin = _accessRightUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(saveCompanyAccessRightRequest.CompanyAdminId);
                    LogAccessCodeChanges(publicationChanges, saveCompanyAccessRightRequest, companyAdmin, subSite.SiteID, subSite.SiteCode);                    
                }
                status = AccessRightResponseStatus.Success;
            }
            return status;
        }

        /// <summary>
        /// Saves the codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        private void SaveCodes(SaveCompanyAccessRightRequest requestData)
        {

            var subSiteAccess = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(requestData.CompanyId);
            var subSiteIds = GetSubSiteIds(subSiteAccess, requestData.AccessCodes.HasItem() ? requestData.AccessCodes.Select(x => x.SubSiteId).Distinct().ToList() : null);
            var companyAdmin = _accessRightUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(requestData.CompanyAdminId);
            if (subSiteIds.HasItem())
            {
                requestData.CustomerCompanyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(requestData.CompanyId);
                foreach (var item in subSiteIds)
                {
                    var subSiteCode = subSiteAccess.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == item).Select(x => x.Field<string>("Code")).FirstOrDefault();
                    SaveAccessCodesSubSiteWise(requestData, companyAdmin, item, subSiteCode);
                }
                SaveBookLicense(requestData, companyAdmin, requestData.CompanyId);
                SaveBookContract(requestData);
                ExpireAccessCodeByCompany(requestData.CompanyId);
            }
        }

        /// <summary>
        /// Logs the access code change.
        /// </summary>
        /// <param name="log">The log.</param>
        private void LogAccessCodeChange(ApplicationUsageLog log)
        {
            if (log != null)
            {
                var logRequestData = new ApplicationUsageLog
                {
                    Timestamp = DateTime.Now,
                    EventId = log.EventId,
                    ChangesMade = log.ChangesMade,
                    ChangesMadeByUserId = log.ChangesMadeByUserId,
                    UserId = log.UserId,
                    AdministratorName = log.AdministratorName,
                    AdministratorCompanyName = log.AdministratorCompanyName,
                    CustomerCompanyName = log.CustomerCompanyName,
                    CustomerCompanyId = log.CompanyId,
                    SubSiteId = log.SubSiteId
                };
                _log.LogApplicationUsage(logRequestData);
            }

        }

        /// <summary>
        /// Accesses the code cache for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        private void ExpireAccessCodeByCompany(int companyId)
        {
            _accessCodeCache.ExpireCompanyAccessCodeCache(companyId);
            _accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(companyId);
            _accessCodeCache.ExpireCompanyExcludedAccessCodeCache(companyId);
        }

        /// <summary>
        /// Saves the access codes sub site wise.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="adminInfo">The admin information.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private void SaveAccessCodesSubSiteWise(SaveCompanyAccessRightRequest requestData, AppUserDTO adminInfo, int subSiteId, string subSiteCode)
        {
            var digibiebAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetAssignedDigibiebAccessCodesBySubSite(subSiteId, requestData.CompanyId);
            var savedAccessCodes = new List<AccessCodesDTO>();
            if (digibiebAccessCodes.HasItem() && requestData.BookAccess.HasItem())
            {
                var accessCodeIds = requestData.BookAccess.Select(x => x.AccessCodeId).Distinct().ToList();
                if (accessCodeIds.HasItem())
                {
                    var drAccess = digibiebAccessCodes.Where(x => accessCodeIds.Contains(x.AccessCodeID)).Select(x => x).ToList();
                    if (drAccess.HasItem())
                    {
                        savedAccessCodes.AddRange(drAccess);
                    }
                }
            }
            if (savedAccessCodes.HasItem())
            {
                var assignCompanyAccessCode = GetAssignedAccessCodesForCompany(savedAccessCodes, requestData, subSiteId);
                var removeCompanyAccessCode = GetRemovedAccessCodesForCompany(savedAccessCodes, requestData, subSiteId);
                var updateCompanyAccessCode = UpdateAccessCodesForCompany(savedAccessCodes, requestData, subSiteId);
                var publisherChange = GetAccessCodesChanges(assignCompanyAccessCode, updateCompanyAccessCode, removeCompanyAccessCode, requestData.BookAccess);
                if (publisherChange.HasItem())
                {
                    LogAccessCodeChanges(publisherChange, requestData, adminInfo, subSiteId, subSiteCode);
                }
            }
            else
            {
                if (requestData.AccessCodes.HasItem())
                {
                    var subSiteAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteId).Select(x => x).ToList();
                    if (subSiteAccessCodes.HasItem())
                    {
                        var companyAccessData = Mapper.Map<List<CompanyAccessCode>, List<CompanyAccess>>(subSiteAccessCodes);
                        companyAccessData = companyAccessData.GroupBy(x => x.AccessCodeID).Select(x => x.First()).ToList();
                        _accessRightUnitOfWork.CompanyAccessRepository.AddAccessCode(companyAccessData);
                        var eventType = companyAccessData.Exists(x => x.IsExcluded) ? DigibiebAccessCodeActionType.Remove : DigibiebAccessCodeActionType.Assign;
                        var publisherChange = GetAccessCodeChangesForCompany(subSiteAccessCodes, eventType, requestData.BookAccess);
                        if (publisherChange.HasItem())
                        {
                            LogAccessCodeChanges(publisherChange, requestData, adminInfo, subSiteId, subSiteCode);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Saves the book license.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="adminInfo">The admin information.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SaveBookLicense(SaveCompanyAccessRightRequest requestData, AppUserDTO adminInfo, int companyId)
        {
            var results = GetBooks(requestData, companyId);
            decimal? creditUsed;
            if (results.Item1.HasItem())
            {
                _accessRightUnitOfWork.BookLicenseRepository.AddBookLicense(requestData.CompanyAdminId, results.Item1);
                requestData.IsSendMail = SavePurchase(requestData.CompanyAdminId, DigibiebAccessCodeActionType.Assign, results.Item1, requestData.BookAccess, out creditUsed);
                requestData.CreditUsed = creditUsed;
            }
            if (results.Item2.HasItem())
            {
                _accessRightUnitOfWork.BookLicenseRepository.UpdateBookLicense(companyId, requestData.CompanyAdminId, results.Item2);
                var licenseChanges = GetLicenseChangesForCompany(results.Item2, requestData.BookAccess);
                if (licenseChanges.HasItem())
                {
                    var batchCount = licenseChanges.Count > BatchSize ? licenseChanges.Count / BatchSize : 0;
                    do
                    {
                        var licenseChangeLogs = licenseChanges.Skip(batchCount * BatchSize).Take(BatchSize).ToList();
                        var licenseChangeLog = new StringBuilder();
                        foreach (var changes in licenseChangeLogs)
                        {
                            licenseChangeLog.Append(changes + ", ");
                        }
                        var changesMade = AuditTrail.CompanyAccessToSource + " " + licenseChangeLog.ToString();
                        var log = new ApplicationUsageLog { EventId = EventType.ChangeCompanyAccessRights, ChangesMade = changesMade, AdministratorName = "ApplyBookContract service", CustomerCompanyName = requestData.CustomerCompanyName, CompanyId = requestData.CompanyId, CustomerCompanyId = requestData.CompanyId };
                        if (!requestData.IsServiceCall)
                        {
                            log.ChangesMadeByUserId = requestData.CompanyAdminId;
                            log.AdministratorName = adminInfo?.FullName;
                            log.AdministratorCompanyName = adminInfo?.CompanyName;
                        }
                        LogAccessCodeChange(log);
                        batchCount--;
                    } while (batchCount >= 0);
                }
                requestData.IsSendMail = SavePurchase(requestData.CompanyAdminId, DigibiebAccessCodeActionType.Change, results.Item2, requestData.BookAccess, out creditUsed);
                requestData.CreditUsed = creditUsed;
            }
            if (results.Item3.HasItem())
            {
                var removeBookIds = results.Item3.Select(x => x.Id).ToList();
                _accessRightUnitOfWork.BookLicenseRepository.RemoveBookLicense(companyId, removeBookIds);
                SavePurchase(requestData.CompanyAdminId, DigibiebAccessCodeActionType.Remove, results.Item3, requestData.BookAccess, out creditUsed);
            }
            if (results.Item4.HasItem())
            {
                foreach (var accessId in results.Item4)
                {
                    _accessRightUnitOfWork.CompanyAccessRepository.RemoveAccessCodes(requestData.CompanyId, accessId);
                }
            }
        }

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns added,updated and removed item list of book.
        /// </returns>
        private Tuple<List<BookLicenseDTO>, List<BookLicenseDTO>, List<BookLicenseDTO>, List<int>> GetBooks(SaveCompanyAccessRightRequest requestData, int companyId)
        {
            List<int?> sources;
            var mergedBooks = new List<BookLicenseDTO>();
            var savedBooks = _accessRightUnitOfWork.BookLicenseRepository.GetBookLicenseByCompany(companyId);
            if (requestData.BookAccess.HasItem() && savedBooks.HasItem())
            {
                sources = requestData.BookAccess.Select(x => x.SourceId).Distinct().ToList();
                if (sources.HasItem())
                {
                    var books = savedBooks.Where(x => sources.Contains(x.SourceId)).Select(x => x).ToList();
                    if (books.HasItem())
                    {
                        mergedBooks.AddRange(books);
                    }
                }
            }
            if (!mergedBooks.HasItem() && requestData.BookLicenses.HasItem())
            {
                var addBooks = Mapper.Map<ICollection<Model.BusinessModel.AccessRights.BookLicense>, List<BookLicenseDTO>>(requestData.BookLicenses);
                return new Tuple<List<BookLicenseDTO>, List<BookLicenseDTO>, List<BookLicenseDTO>, List<int>>(addBooks, null, null, null);
            }
            var result = GetBooks(mergedBooks, requestData);
            return new Tuple<List<BookLicenseDTO>, List<BookLicenseDTO>, List<BookLicenseDTO>, List<int>>(result.Item1, result.Item2, result.Item3, result.Item4);
        }

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="savedBooks">The saved books.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns added,updated and removed item list of book.
        /// </returns>
        private static Tuple<List<BookLicenseDTO>, List<BookLicenseDTO>, List<BookLicenseDTO>, List<int>> GetBooks(List<BookLicenseDTO> savedBooks, SaveCompanyAccessRightRequest requestData)
        {
            var addBooks = new List<BookLicenseDTO>();
            var updateBooks = new List<BookLicenseDTO>();
            var removeBooks = new List<BookLicenseDTO>();
            var removeBookAccess = new List<int>();
            List<int?> sources;
            if (requestData.BookLicenses.HasItem())
            {
                sources = savedBooks.Select(x => x.SourceId).Distinct().ToList();
                if (sources.HasItem())
                {
                    var assignBooks = requestData.BookLicenses.Where(x => !sources.Contains(x.SourceId)).Select(x => x).ToList();
                    if (assignBooks.HasItem())
                    {
                        addBooks = Mapper.Map<ICollection<Model.BusinessModel.AccessRights.BookLicense>, List<BookLicenseDTO>>(assignBooks);
                    }
                }
                foreach (var book in savedBooks)
                {
                    var bookLicense = requestData.BookLicenses.FirstOrDefault(x => x.SourceId == book.SourceId && !x.IsExcluded);
                    if (bookLicense != null)
                    {
                        if (bookLicense.ExtendLicense)
                        {
                            if (bookLicense.License + book.License > 0)
                            {
                                book.License = bookLicense.License;
                                updateBooks.Add(book);
                            }
                            else
                            {
                                removeBooks.Add(book);
                                if (requestData.BookAccess.HasItem())
                                {
                                    var bookAccess = requestData.BookAccess.FirstOrDefault(x => x.SourceId == book.SourceId);
                                    if (bookAccess != null)
                                    {
                                        removeBookAccess.Add(bookAccess.AccessCodeId);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        removeBooks.Add(book);
                    }
                }
            }
            else
            {
                removeBooks.AddRange(savedBooks);
            }
            return new Tuple<List<BookLicenseDTO>, List<BookLicenseDTO>, List<BookLicenseDTO>, List<int>>(addBooks, updateBooks, removeBooks, removeBookAccess);
        }

        /// <summary>
        /// Gets the license changes for company.
        /// </summary>
        /// <param name="updateBookLicense">The update book license.</param>
        /// <param name="bookAccess">The book access.</param>
        /// <returns>
        /// Returns license changes/update details  
        /// </returns>
        private static ICollection<string> GetLicenseChangesForCompany(ICollection<BookLicenseDTO> updateBookLicense, ICollection<DigibiebBookAccess> bookAccess)
        {
            var accessCodeChanges = new List<string>();
            var companyAccessCode = (from item in updateBookLicense let book = bookAccess.FirstOrDefault(x => x.SourceId == item.SourceId) where book != null select new CompanyAccessCode { Id = book.AccessCodeId, PublisherName = book.Publisher, License = item.License, PublicationTitleName = book.Title }).ToList();
            accessCodeChanges.AddRange(GetAccessCodeChangesForCompany(companyAccessCode, DigibiebAccessCodeActionType.Change, bookAccess));
            return accessCodeChanges;
        }

        /// <summary>
        /// Gets the access codes changes.
        /// </summary>
        /// <param name="addCompanyAccess">The add company access.</param>
        /// <param name="updateCompanyAccess">The update company access.</param>
        /// <param name="deleteCompanyAccess">The delete company access.</param>
        /// <param name="bookAccess">The book access.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private ICollection<string> GetAccessCodesChanges(ICollection<CompanyAccessCode> addCompanyAccess, ICollection<CompanyAccessCode> updateCompanyAccess, ICollection<CompanyAccessCode> deleteCompanyAccess, ICollection<DigibiebBookAccess> bookAccess)
        {
            var accessCodeChanges = new List<string>();
            if (addCompanyAccess.HasItem())
            {
                var accessCode = Mapper.Map<ICollection<CompanyAccessCode>, ICollection<CompanyAccess>>(addCompanyAccess);
                accessCode = accessCode.GroupBy(x => x.AccessCodeID).Select(x => x.First()).ToList();
                _accessRightUnitOfWork.CompanyAccessRepository.AddAccessCode(accessCode);
                accessCodeChanges.AddRange(GetAccessCodeChangesForCompany(addCompanyAccess, DigibiebAccessCodeActionType.Assign, bookAccess));
            }
            if (updateCompanyAccess.HasItem())
            {
                var accessCode = Mapper.Map<List<CompanyAccessCode>, List<CompanyAccess>>(updateCompanyAccess.ToList());
                _accessRightUnitOfWork.CompanyAccessRepository.UpdateAccessCode(accessCode);
                accessCodeChanges.AddRange(GetAccessCodeChangesForCompany(updateCompanyAccess, DigibiebAccessCodeActionType.Change, bookAccess));
            }
            if (deleteCompanyAccess.HasItem())
            {
                foreach (var deleteAccessCode in deleteCompanyAccess.Select(Mapper.Map<CompanyAccessCode, CompanyAccess>))
                {
                    _accessRightUnitOfWork.CompanyAccessRepository.DeleteAccessCode(deleteAccessCode);
                }
                accessCodeChanges.AddRange(GetAccessCodeChangesForCompany(deleteCompanyAccess, DigibiebAccessCodeActionType.Remove, bookAccess));
            }
            return accessCodeChanges;
        }

        /// <summary>
        /// Gets the access code changes for company.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="action">The action.</param>
        /// <param name="bookAccess">The book access.</param>
        /// <returns>
        /// Returns access code changed details
        /// </returns>
        private static ICollection<string> GetAccessCodeChangesForCompany(ICollection<CompanyAccessCode> accessCodes, string action, ICollection<DigibiebBookAccess> bookAccess)
        {
            var changeMade = new List<string>();
            if (accessCodes.HasItem())
            {
                foreach (var item in accessCodes)
                {
                    if (bookAccess.HasItem())
                    {
                        var book = bookAccess.FirstOrDefault(x => x.AccessCodeId == item.Id);
                        if (book != null && book.Price > 0)
                        {
                            item.License = item.License > book.License ? item.License - book.License : item.License;
                        }
                    }
                    if (string.Equals(DigibiebAccessCodeActionType.Assign, action, StringComparison.Ordinal) || string.Equals(DigibiebAccessCodeActionType.Change, action, StringComparison.Ordinal))
                    {
                        changeMade.Add(CompanyLoggingInfo.AccessIndicator + (item.HasAccessToAll ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff) + ", ");
                        changeMade.Add(AuditTrail.AccessExcludedIndicator + (item.IsExcluded ? AuditTrail.AccessExcludedOn : AuditTrail.AccessExcludedOff) + ", ");
                    }
                    else if (string.Equals(DigibiebAccessCodeActionType.Remove, action, StringComparison.Ordinal))
                    {
                        changeMade.Add(CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.AccessOff + ", ");
                        changeMade.Add(AuditTrail.AccessExcludedIndicator + (item.IsExcluded ? AuditTrail.AccessExcludedOn : AuditTrail.AccessExcludedOff) + ", ");
                    }
                    changeMade.Add(AuditTrail.PublisherName + item.PublisherName + ", ");
                    changeMade.Add(AuditTrail.PublicationTitleName + item.PublicationTitleName + ", ");
                    switch (action)
                    {
                        case DigibiebAccessCodeActionType.Assign:
                            changeMade.Add(CompanyLoggingInfo.License + (item.HasAccessToAll ? CompanyLoggingInfo.LicenseAssign : CompanyLoggingInfo.LicenseRemove) + ", ");
                            break;
                        case DigibiebAccessCodeActionType.Remove:
                            changeMade.Add(CompanyLoggingInfo.License + CompanyLoggingInfo.LicenseRemove + ", ");
                            break;
                        case DigibiebAccessCodeActionType.Change:
                            changeMade.Add(CompanyLoggingInfo.License + CompanyLoggingInfo.LicenseChange + ", ");
                            break;
                    }
                    changeMade.Add(CompanyLoggingInfo.BookLicense + item.License.ToString(CultureInfo.InvariantCulture));
                }
            }
            return changeMade;
        }

        /// <summary>
        /// Gets the assign access codes for company.
        /// </summary>
        /// <param name="saveAccessCodes">The save access codes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns assigned access code list.
        /// </returns>
        private static ICollection<CompanyAccessCode> GetAssignedAccessCodesForCompany(ICollection<AccessCodesDTO> saveAccessCodes, SaveCompanyAccessRightRequest requestData, int subSiteId)
        {
            var assignCompanyAccessCode = new Collection<CompanyAccessCode>();
            if (requestData.AccessCodes.HasItem())
            {
                var siteWiseAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteId).Select(x => x).ToList();                
                foreach (var item in siteWiseAccessCodes)
                {
                    var accessCode = saveAccessCodes.Where(x => x.AccessCodeID == item.Id).Select(x => x).ToArray();
                    if (!accessCode.HasItem())
                    {
                        assignCompanyAccessCode.Add(item);
                    }
                }
            }
            return assignCompanyAccessCode;
        }

        /// <summary>
        /// Gets the removed access codes for company.
        /// </summary>
        /// <param name="saveAccessCodes">The save access codes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns removed access code 
        /// </returns>
        private static ICollection<CompanyAccessCode> GetRemovedAccessCodesForCompany(ICollection<AccessCodesDTO> saveAccessCodes, SaveCompanyAccessRightRequest requestData, int subSiteId)
        {
            var removeCompanyAccessCode = new List<CompanyAccessCode>();
            if (!requestData.IsPreventAccessRemove)
            {
                var siteWiseAccessCodes = new List<CompanyAccessCode>();
                if (requestData.AccessCodes.HasItem())
                {
                    siteWiseAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteId).Select(x => x).ToList();
                }
                removeCompanyAccessCode.AddRange(GetRemoveCompanyAccessCodes(saveAccessCodes, requestData, subSiteId, siteWiseAccessCodes));
            }

            return removeCompanyAccessCode;
        }



        /// <summary>
        /// Updates the access codes for company.
        /// </summary>
        /// <param name="saveAccessCodes">The save access codes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns update access code
        /// </returns>
        private static ICollection<CompanyAccessCode> UpdateAccessCodesForCompany(ICollection<AccessCodesDTO> saveAccessCodes, SaveCompanyAccessRightRequest requestData, int subSiteId)
        {
            var siteWiseAccessCodes = new List<CompanyAccessCode>();
            var updateCompanyAccessCode = new List<CompanyAccessCode>();
            if (requestData.AccessCodes.HasItem())
            {
                siteWiseAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteId).Select(x => x).ToList();
            }

            if (siteWiseAccessCodes.HasItem())
            {
                foreach (var item in saveAccessCodes)
                {
                    var accessCodeId = item.AccessCodeID;
                    var accessCode = siteWiseAccessCodes.Find(x => x.Id == accessCodeId);
                    if (accessCode != null && accessCode.IsExcluded != item.IsExclude)
                    {
                        updateCompanyAccessCode.Add(accessCode);
                    }
                }
            }
            return updateCompanyAccessCode;
        }

        /// <summary>
        /// Gets the sub site ids.
        /// </summary>
        /// <param name="siteAccess">The site access.</param>
        /// <param name="subSiteIds">The sub site ids.</param>
        /// <returns>
        /// Returns sub site list
        /// </returns>
        private static ICollection<int> GetSubSiteIds(DataSet siteAccess, ICollection<int> subSiteIds)
        {
            List<int> subSites = null;
            if (subSiteIds.HasItem())
            {
                subSites = (List<int>)subSiteIds;
                if (siteAccess.HasData())
                {
                    var excludeSiteIds = siteAccess.Tables[0].AsEnumerable().Where(x => !subSiteIds.Contains(x.Field<int>("SiteID"))).Select(x => x.Field<int>("SiteID")).ToList();
                    if (excludeSiteIds.HasItem())
                    {
                        subSites.AddRange(excludeSiteIds);
                    }
                }
            }
            else
            {
                if (siteAccess.HasData())
                {
                    subSites = siteAccess.Tables[0].AsEnumerable().Select(x => x.Field<int>("SiteID")).ToList();
                }
            }
            return subSites;
        }

        /// <summary>
        /// Saves the purchase.
        /// </summary>
        /// <param name="addedBy">The added by.</param>
        /// <param name="action">The action.</param>
        /// <param name="bookLicenses">The book licenses.</param>
        /// <param name="bookAccess">The book access.</param>
        /// <param name="creditUsed">The credit used.</param>
        /// <returns>
        /// Returns purchase status.
        /// </returns>
        private bool SavePurchase(int addedBy, string action, ICollection<BookLicenseDTO> bookLicenses, ICollection<DigibiebBookAccess> bookAccess, out decimal? creditUsed)
        {
            var isPurchased = false;
            creditUsed = null;
            foreach (var bookItem in bookLicenses)
            {
                var isExcluded = false;
                var book = bookAccess.FirstOrDefault(x => x.SourceId == bookItem.SourceId);
                if (bookItem.IsExcluded)
                {
                    isExcluded = true;
                }
                var eventType = isExcluded ? DigibiebAccessCodeActionType.Remove : action;
                if (book != null)
                {
                    if (string.Equals(eventType, DigibiebAccessCodeActionType.Remove, StringComparison.OrdinalIgnoreCase))
                    {
                        bookItem.License = 0;
                    }
                    var bookPurchaseId = _accessRightUnitOfWork.BookPurchaseRepository.SaveBook(new BookPurchase { CompanyId = bookItem.CompanyId, License = bookItem.License, Publisher = book.Publisher, Price = book.Price, AddedBy = addedBy, AddedFrom = book.AddedFrom, PurchasedDate = DateTime.Now, Remarks = eventType, Reference = book.Reference, SourceId = bookItem.SourceId });
                    var addedFrom = book.AddedFrom;
                    isPurchased = true;
                    if (string.Equals(book.AddedFrom, DigibiebAddedFromType.Shopping, StringComparison.OrdinalIgnoreCase) && !string.Equals(eventType, DigibiebAccessCodeActionType.Remove, StringComparison.OrdinalIgnoreCase))
                    {
                        var bookContractExist = _accessRightUnitOfWork.BookContractRepository.IsExist(bookItem.CompanyId, book.Publisher);
                        if (!bookContractExist)
                        {
                            var onHandLibraryCredits = _accessRightUnitOfWork.LibraryCreditRepository.GetOnHandLibraryCredits(bookItem.CompanyId, book.Publisher);
                            if (onHandLibraryCredits.HasItem())
                            {
                                addedFrom = DigibiebAddedFromType.ShoppingCredit;
                                PurchaseBookByCredit(addedBy, out creditUsed, bookItem, book, onHandLibraryCredits, bookPurchaseId);
                            }
                        }
                    }
                    if (bookPurchaseId > 0 && !string.Equals(eventType, DigibiebAccessCodeActionType.Remove, StringComparison.OrdinalIgnoreCase))
                    {
                        LogBookPurchaseDetails(book, bookItem, addedBy, addedFrom);
                    }
                }
            }
            return isPurchased;
        }

        /// <summary>
        /// Purchases the book by credit.
        /// </summary>
        /// <param name="addedBy">The added by.</param>
        /// <param name="creditUsed">The credit used.</param>
        /// <param name="bookItem">The book item.</param>
        /// <param name="book">The book.</param>
        /// <param name="onHandLibraryCredits">The on hand library credits.</param>
        /// <param name="bookPurchaseId">The book purchase identifier.</param>
        private void PurchaseBookByCredit(int addedBy, out decimal? creditUsed, BookLicense bookItem, DigibiebBookAccess book, ICollection<LibraryCredit> onHandLibraryCredits, long bookPurchaseId)
        {
            var changeString = new StringBuilder();
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.PurchaseBook, UsageLoggingControlCharacters.Linefeed));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.Company, _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(bookItem.CompanyId)));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.Publisher, book.Publisher));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.PublicationTitle, book.Title));
            creditUsed = 0;
            var creditPurchased = false;
            var purchaseAmount = book.Price * bookItem.License;
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", ", ", LibraryCreditLoggingInfo.PurchaseAmount, purchaseAmount.ToString(CultureInfo.InvariantCulture), UsageLoggingControlCharacters.Linefeed));
            changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.CreditDetail, UsageLoggingControlCharacters.Linefeed));
            foreach (var onHandLibraryCredit in onHandLibraryCredits)
            {
                var transactionDetails = _accessRightUnitOfWork.LibraryCreditTransactionRepository.GetTransactionAmounts(onHandLibraryCredit.Id);
                decimal transactionAmount = 0;
                if (transactionDetails.HasItem())
                {
                    transactionAmount = transactionDetails.Aggregate(transactionAmount, (current, transactionDetail) => current + transactionDetail);
                }

                long libraryCreditTransactionId;
                var creditAmount = onHandLibraryCredit.Amount - transactionAmount;
                changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", LibraryCreditLoggingInfo.CreditId, onHandLibraryCredit.Id.ToString(CultureInfo.InvariantCulture)));
                if (purchaseAmount >= creditAmount)
                {
                    purchaseAmount = purchaseAmount - creditAmount;
                    libraryCreditTransactionId = _accessRightUnitOfWork.LibraryCreditTransactionRepository.Add(new LibraryCreditTransaction
                    {
                        LibraryCreditId = onHandLibraryCredit.Id,
                        Amount = creditAmount,
                        TransactionBy = addedBy
                    });
                    changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.CreditUsed, creditAmount.ToString(CultureInfo.InvariantCulture)));
                    creditUsed = creditUsed + creditAmount;
                    _accessRightUnitOfWork.LibraryCreditRepository.Update(onHandLibraryCredit.Id);
                    changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.Note, LibraryCreditLoggingInfo.AllCreditUsed));
                }
                else
                {
                    libraryCreditTransactionId = _accessRightUnitOfWork.LibraryCreditTransactionRepository.Add(new LibraryCreditTransaction
                    {
                        LibraryCreditId = onHandLibraryCredit.Id,
                        Amount = purchaseAmount,
                        TransactionBy = addedBy
                    });
                    creditUsed = creditUsed + purchaseAmount;
                    creditPurchased = true;
                    changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.CreditUsed, purchaseAmount.ToString(CultureInfo.InvariantCulture)));
                    changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.RemainingCredit, (creditAmount - purchaseAmount).ToString(CultureInfo.InvariantCulture)));
                    changeString.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", ", ", LibraryCreditLoggingInfo.Note, LibraryCreditLoggingInfo.PartialCreditUsed));
                }

                if (bookPurchaseId > 0 && libraryCreditTransactionId > 0)
                {
                    _accessRightUnitOfWork.BookPurchaseCreditTransactionMapping.Add(new BookPurchaseCreditTransactionMapping { BookPurchaseId = bookPurchaseId, LibraryCreditTransactionId = libraryCreditTransactionId });
                }
                if (creditPurchased) break;
            }

            if (bookPurchaseId > 0)
            {
                LogBookPurchaseByCredit(changeString.ToString(), addedBy);
                _accessRightUnitOfWork.BookPurchaseRepository.UpdateAddedFrom(bookPurchaseId);
            }
        }

        /// <summary>
        /// Saves the book contract.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        private void SaveBookContract(SaveCompanyAccessRightRequest requestData)
        {
            if (requestData != null && requestData.CompanyId > 0 && requestData.BookContracts.HasItem())
            {
                _accessRightUnitOfWork.BookContractRepository.Remove(requestData.CompanyId);
                _accessRightUnitOfWork.BookContractRepository.Add(requestData.CompanyId, Mapper.Map<ICollection<BookContract>, ICollection<LI.Data.Entity.BookContract>>(requestData.BookContracts.Where(x => x.IsApply).ToList()));
            }
        }

        /// <summary>
        /// Gets the remove company access codes.
        /// </summary>
        /// <param name="saveAccessCodes">The save access codes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="siteWiseAccessCodes">The site wise access codes.</param>
        /// <returns>
        /// Returns i collection
        /// </returns>
        private static ICollection<CompanyAccessCode> GetRemoveCompanyAccessCodes(ICollection<AccessCodesDTO> saveAccessCodes, SaveCompanyAccessRightRequest requestData, int subSiteId, ICollection<CompanyAccessCode> siteWiseAccessCodes)
        {
            var removeCompanyAccessCode = new List<CompanyAccessCode>();
            if (siteWiseAccessCodes.HasItem())
            {
                foreach (var saveAccessCodeId in saveAccessCodes.Select(x => x.AccessCodeID))
                {
                    var accessCodeId = saveAccessCodeId;
                    var accessCode = siteWiseAccessCodes.FirstOrDefault(x => x.Id == accessCodeId);
                    if (accessCode == null)
                    {
                        var bookAccess = new DigibiebBookAccess();
                        if (requestData.BookAccess.HasItem())
                        {
                            bookAccess = requestData.BookAccess.FirstOrDefault(x => x.AccessCodeId == accessCodeId);
                        }
                        removeCompanyAccessCode.Add(new CompanyAccessCode { CompanyId = requestData.CompanyId, SubSiteId = subSiteId, Id = accessCodeId, PublisherName = bookAccess?.Publisher, PublicationTitleName = bookAccess?.Title });
                    }
                }
            }
            else
            {
                foreach (var saveAccessCodeId in saveAccessCodes.Select(x => x.AccessCodeID))
                {
                    var bookAccess = new DigibiebBookAccess();
                    if (requestData.BookAccess.HasItem())
                    {
                        bookAccess = requestData.BookAccess.FirstOrDefault(x => x.AccessCodeId == saveAccessCodeId);
                    }
                    removeCompanyAccessCode.Add(new CompanyAccessCode { CompanyId = requestData.CompanyId, SubSiteId = subSiteId, Id = saveAccessCodeId, PublisherName = bookAccess?.Publisher, PublicationTitleName = bookAccess?.Title });
                }
            }
            return removeCompanyAccessCode;
        }

        /// <summary>
        /// Logs the book purchase by credit.
        /// </summary>
        /// <param name="changeMade">The change made.</param>
        /// <param name="useId">The use identifier.</param>
        private void LogBookPurchaseByCredit(string changeMade, int useId)
        {
            var loggedInUserDetail = _accessRightUnitOfWork.AppUserRepository.UserDetailsByUserId(useId);
            if (loggedInUserDetail != null)
            {
                var companyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(loggedInUserDetail.CompID);
                var logRequestData = new ApplicationUsageLog
                {
                    EventId = EventType.LibraryCredit,
                    UserId = useId,
                    ChangesMadeByUserId = useId,
                    ChangesMade = changeMade,
                    Timestamp = DateTime.Now,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    AdministratorName = loggedInUserDetail.FullName,
                    AdministratorCompanyName = companyName,
                    CustomerCompanyName = companyName,
                    CustomerCompanyId = loggedInUserDetail.CompID
                };
                _log.LogApplicationUsage(logRequestData);
            }
        }

        /// <summary>
        /// Logs the book purchase details.
        /// </summary>
        /// <param name="bookAccess">The book access.</param>
        /// <param name="bookLicense">The book license.</param>
        /// <param name="addedBy">The added by.</param>
        /// <param name="addedFrom">The added from.</param>
        private void LogBookPurchaseDetails(DigibiebBookAccess bookAccess, BookLicense bookLicense, int addedBy, string addedFrom)
        {
            int? userId = null;
            int? changesMadeByUserId = addedBy;
            if (string.Equals(addedFrom, DigibiebAddedFromType.Shopping, StringComparison.OrdinalIgnoreCase) || string.Equals(addedFrom, DigibiebAddedFromType.ShoppingCredit, StringComparison.OrdinalIgnoreCase))
            {
                userId = addedBy;
                changesMadeByUserId = null;
            }
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.LibraryBookPurchase,
                Timestamp = DateTime.Now,
                UserId = userId,
                ChangesMadeByUserId = changesMadeByUserId,
                DocumentSource = bookAccess.Source,
                CompanyId = bookLicense.CompanyId,
                Publisher = bookAccess.Publisher,
                BookPurchasedFrom = addedFrom,
                LanguageCode = UiCultureCode,
                Licenses = bookLicense.License,
                PreventSubSiteLogging = true,
                Remarks = "SourceId=" + bookLicense.SourceId
            };
            _log.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Logs the access code changes.
        /// </summary>
        /// <param name="licenseChanges">The license changes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="adminInfo">The admin information.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        private void LogAccessCodeChanges(ICollection<string> licenseChanges, SaveCompanyAccessRightRequest requestData, AppUserDTO adminInfo, int subSiteId, string subSiteCode)
        {
            var batchCount = licenseChanges.Count > BatchSize ? licenseChanges.Count / BatchSize : 0;
            do
            {
                var licenseChangeLogs = licenseChanges.Skip(batchCount * BatchSize).Take(BatchSize).ToList();
                var licenseChangeLog = new StringBuilder();
                foreach (var changes in licenseChangeLogs)
                {
                    licenseChangeLog.Append(changes + ", ");
                }
                var changesMade = AuditTrail.CompanyAccessToSource + " " + AuditTrail.SubSiteCode + " " + subSiteCode + "  " + licenseChangeLog.ToString();
                var log = new ApplicationUsageLog { EventId = EventType.ChangeCompanyAccessRights, ChangesMade = changesMade, AdministratorName = "ApplyBookContract service", CustomerCompanyName = requestData.CustomerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = subSiteId, CustomerCompanyId = requestData.CompanyId };
                if (!requestData.IsServiceCall)
                {
                    log.ChangesMadeByUserId = requestData.CompanyAdminId;
                    log.AdministratorName = adminInfo?.FullName;
                    log.AdministratorCompanyName = adminInfo?.CompanyName;
                }
                LogAccessCodeChange(log);
                batchCount--;
            } while (batchCount >= 0);
        }

        #endregion
    }
}
