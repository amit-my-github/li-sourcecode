using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Publisher;
using LI.ServiceProxy.AccessRights;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Digibieb;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Library;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Digibieb;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using LumenWorks.Framework.IO.Csv;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.AccessRight
{


    /// <summary>
    /// library access right controller class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class LibraryAccessRightController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The digibieb access rights service
        /// </summary>
        private IDigibiebAccessCodeRightsServiceProxy _digibiebaccessRightsService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The book collection service proxy
        /// </summary>
        private ILibraryBookCollectionServiceProxy _bookCollectionServiceProxy;

        /// <summary>
        /// The library credit service
        /// </summary>
        private ILibraryCreditServiceProxy _libraryCreditService;

        /// <summary>
        /// The isbn
        /// </summary>
        private const string Isbn = "ISBN";

        /// <summary>
        /// The title
        /// </summary>
        private const string Title = "Title";

        /// <summary>
        /// The publisher
        /// </summary>
        private const string Publisher = "Publisher";

        /// <summary>
        /// The no access code
        /// </summary>
        private const string NoAccessCode = "NoAccessCode";

        /// <summary>
        /// The invalid file format
        /// </summary>

        private const string InvalidFileFormat = "InvalidFileFormat";

        /// <summary>
        /// The access right save
        /// </summary>
        private const string AccessRightSave = "AccessRightSave";

        /// <summary>
        /// The invalid file type
        /// </summary>
        private const string InvalidFileType = "InvalidFileType";

        /// <summary>
        /// The license
        /// </summary>
        private const string License = "License";

        /// <summary>
        /// The upload successfully
        /// </summary>
        private const string UploadSuccessfully = "UploadSuccessfully";

        /// <summary>
        /// The Mandatory field missing
        /// </summary>
        private const string MandatoryFieldMissing = "MandatoryFieldMissing";

        /// <summary>
        /// The import no data
        /// </summary>
        private const string ImportNoData = "ImportNoData";

        /// <summary>
        /// The invalid data
        /// </summary>
        private const string InvalidData = "InvalidData";

        /// <summary>
        /// The invalid isbn
        /// </summary>
        private const string InvalidIsbn = "InvalidIsbn";

        /// <summary>
        /// The invalid header
        /// </summary>
        private const string InvalidHeader = "InvalidHeader";

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;



        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the digibieb access rights service.
        /// </summary>
        /// <value>
        /// The digibieb access rights service.
        /// </value>
        public IDigibiebAccessCodeRightsServiceProxy DigibiebAccessRightsService
        {
            get { return _digibiebaccessRightsService ?? (_digibiebaccessRightsService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDigibiebAccessCodeRightsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _digibiebaccessRightsService = value; }
        }

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get { return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// this instance indicate company admin if value is true otherwise not
        /// </value>
        private static bool IsCompanyAdmin
        {
            get { return SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator); }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the library credit service.
        /// </summary>
        /// <value>
        /// The library credit service.
        /// </value>
        public ILibraryCreditServiceProxy LibraryCreditService
        {
            get { return _libraryCreditService ?? (_libraryCreditService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCreditServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _libraryCreditService = value; }
        }

        /// <summary>
        /// Gets or sets the library book collection service.
        /// </summary>
        /// <value>
        /// The library book collection service.
        /// </value>
        public ILibraryBookCollectionServiceProxy LibraryBookCollectionService
        {
            get { return _bookCollectionServiceProxy ?? (_bookCollectionServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryBookCollectionServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _bookCollectionServiceProxy = value; }
        }


        #endregion

        #region Methods

        /// <summary>
        /// Default action method for digibieb access right page.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// access codes view
        /// </returns>
        public ActionResult Index(int? companyId)
        {
            var userCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId ?? 0;

            var digibiebAccessRight = new AccessRightViewModel
            {
                CompanyId = userCompanyId,
            };
            digibiebAccessRight.ImportOptions.AddRange(GetImportOptions());
            var digibiebAccess = DigibiebAccessRightsService.GetPublishers(userCompanyId);
            if (digibiebAccess.HasItem())
            {
                digibiebAccessRight.Publishers = digibiebAccess;
            }
            digibiebAccessRight.CompanyName = CompanyManagementService.GetCompanyNameById(companyId ?? 0);
            if (!digibiebAccessRight.Publishers.HasItem())
            {
                var frontEndActionMessageViewModel = GetMessage(NoAccessCode);
                digibiebAccessRight.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return View(digibiebAccessRight);
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Access code binding information of publisher based on publisher name
        /// </returns>
        public ActionResult GetDigibiebAccessCodesByPublisher(string publisher, int? companyId, string searchText)
        {
            var userCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId ?? 0;
            var accessCodes = DigibiebAccessRightsService.GetDigibiebAccessCodesByPublisher(publisher, userCompanyId, searchText);
            return Json(accessCodes, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves digibieb access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns response status 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveDigibiebAccessCodes(int? companyId, LibraryAccessRightRequestViewModel saveRequestViewModel)
        {
            if (!ModelState.IsValid)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var saveResponseViewModel = new SaveAccessRightResponseViewModel();
            if (saveRequestViewModel.BookContracts.HasItem())
            {
                foreach (var bookContract in saveRequestViewModel.BookContracts)
                {
                    if (!string.IsNullOrWhiteSpace(bookContract.StartDate) && !ValidateDate(bookContract.StartDate))
                    {
                        return SetInvalidDateStatus(saveResponseViewModel);
                    }
                    if (!string.IsNullOrWhiteSpace(bookContract.EndDate) && !ValidateDate(bookContract.EndDate))
                    {
                        return SetInvalidDateStatus(saveResponseViewModel);
                    }
                    if ((!string.IsNullOrWhiteSpace(bookContract.StartDate) || !string.IsNullOrWhiteSpace(bookContract.EndDate)) && !IsValidDate(bookContract.StartDate, bookContract.EndDate))
                    {
                        return SetInvalidDateStatus(saveResponseViewModel);
                    }
                }
            }
            var status = SaveForCompany(companyId, saveRequestViewModel);
            if (string.Equals(status, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                saveResponseViewModel.Status = status;
                if (saveRequestViewModel.InvalidAccessCodes != null)
                {
                    saveResponseViewModel.FrontEndActionMessageViewModel = GetMessage(AccessRightSave);
                    var message = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminAccessRightSaveMessageWithNoSubSite + Convert.ToString(string.Join(", ", saveRequestViewModel.InvalidAccessCodes), CultureInfo.CurrentCulture) };
                    saveResponseViewModel.FrontEndErrorActionMessageViewModel = message;
                }
                else
                {
                    saveResponseViewModel.FrontEndActionMessageViewModel = GetMessage(AccessRightSave);
                }
            }
            else if (string.Equals(status, AccessRightResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return Json(saveResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Imports the digibieb access.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="importOption">The import option.</param>
        /// <returns>
        /// Returns status or csv file content
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult ImportDigibiebAccess(HttpPostedFileBase file, int? companyId, string importOption)
        {
            if (file == null || string.IsNullOrWhiteSpace(importOption)) return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            var importDigibiebViewModel = new ImportDigibiebAccessCodeViewModel
            {
                Success = false,
                FrontEndActionMessageViewModel = GetMessage(InvalidFileFormat)
            };
            var status = IsValidFile(file);
            if (status != null)
            {
                importDigibiebViewModel.Success = false;
                importDigibiebViewModel.FrontEndActionMessageViewModel = status;
                return Json(importDigibiebViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            }
            var delimiterFormat = Convert.ToChar("\t", CultureInfo.InvariantCulture);
            if (string.Equals(Path.GetExtension(file.FileName), FileExtension.Csv, StringComparison.OrdinalIgnoreCase))
            {
                delimiterFormat = Convert.ToChar(",", CultureInfo.InvariantCulture);
            }
            using (var fileData = new CsvReader(new StreamReader(file.InputStream, Encoding.Default), true, delimiterFormat))
            {
                try
                {
                    var fieldCount = fileData.FieldCount;
                    var csvHeaders = fileData.GetFieldHeaders();
                    if (csvHeaders != null && fieldCount > 1)
                    {
                        var mandatoryFields = GetMustExistFieldsName();
                        var fieldsName = GetFieldsName();
                        if (mandatoryFields.Select(item => csvHeaders.Where(val => string.Equals(val, item, StringComparison.OrdinalIgnoreCase))).Any(item => !item.Any()))
                        {
                            importDigibiebViewModel.Success = false;
                            importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(MandatoryFieldMissing);
                        }
                        else if (Array.Exists(csvHeaders, item => !fieldsName.Contains(item, StringComparer.OrdinalIgnoreCase)))
                        {
                            importDigibiebViewModel.Success = false;
                            importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(InvalidFileFormat);
                        }
                        else
                        {
                            var accessCodes = ReadDigibiebAccessCode(fileData);
                            if (accessCodes.HasItem())
                            {
                                var response = ImportDigibiebAccess(companyId, accessCodes, importOption);
                                if (string.Equals(response.Status, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                                {
                                    importDigibiebViewModel.Success = true;
                                    importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(UploadSuccessfully);
                                    if (response.FailedDigibiebAccesses.HasItem())
                                    {
                                        importDigibiebViewModel.FrontEndActionMessageViewModel.Message = importDigibiebViewModel.FrontEndActionMessageViewModel.Message + " <br/> " + TextResources.AdminDigibiebImportInvalidIsbn + " <br/>  " + string.Join(", ", response.FailedDigibiebAccesses);
                                    }
                                    if (response.NotSavedDigibiebAccesses.HasItem())
                                    {
                                        importDigibiebViewModel.FrontEndActionMessageViewModel.Message = importDigibiebViewModel.FrontEndActionMessageViewModel.Message + " <br/> " + TextResources.AdminAccessRightSaveMessageWithNoSubSite + " <br/>  " + string.Join(", ", response.NotSavedDigibiebAccesses);
                                    }
                                }
                                else if (string.Equals(response.Status, AccessRightResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                                {
                                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                                }
                                else if (string.Equals(response.Status, AccessRightResponseStatus.ImportInvalidIsbn, StringComparison.OrdinalIgnoreCase))
                                {
                                    importDigibiebViewModel.Success = false;
                                    importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(InvalidIsbn);
                                    importDigibiebViewModel.FrontEndActionMessageViewModel.Message = importDigibiebViewModel.FrontEndActionMessageViewModel.Message + " <br/>  " + string.Join(", ", response.FailedDigibiebAccesses);

                                }
                                else
                                {
                                    importDigibiebViewModel.Success = false;
                                    importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(InvalidData);
                                }
                            }
                            else
                            {
                                importDigibiebViewModel.Success = false;
                                importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(ImportNoData);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggingManager.AddErrorId(ex);
                    importDigibiebViewModel.Success = false;
                    importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(InvalidFileFormat);
                    if (ex is ArgumentException)
                    {
                        importDigibiebViewModel.FrontEndActionMessageViewModel = GetMessage(InvalidHeader);
                    }
                    LogManager.LogException(ex, HttpContext);
                    return Json(importDigibiebViewModel, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(importDigibiebViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the library credit.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library credit light box.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadLibraryCredit(int companyId, string publisher)
        {
            if (companyId > 0 && !string.IsNullOrWhiteSpace(publisher))
            {
                var libraryCreditViewModel = new ViewModel.LibraryCreditViewModel
                {
                    Publisher = publisher
                };
                var libraryCredits = LibraryCreditService.GetLibraryCredits(companyId, publisher);
                if (libraryCredits != null && libraryCredits.Count > 0)
                {
                    var total = 0.0m;
                    foreach (var libraryCredit in libraryCredits)
                    {
                        var libraryCreditDetailViewModel = Mapper.Map<LibraryCredit, LibraryCreditDetailViewModel>(libraryCredit);
                        libraryCreditDetailViewModel.BookAmount = CultureManager.FormatNumber(libraryCredit.Amount);
                        libraryCreditDetailViewModel.IsActive = !libraryCredit.IsUsed.HasValue && libraryCredit.EndDate >= DateTime.Now.Date;
                        if (libraryCreditDetailViewModel.IsEnabled && libraryCreditDetailViewModel.IsActive)
                        {
                            total += libraryCreditDetailViewModel.BalanceAmount;
                        }
                        libraryCreditViewModel.LibraryCredits.Add(libraryCreditDetailViewModel);
                    }
                    libraryCreditViewModel.TotalBalance = total;
                }

                return PartialView(PartialViewPath.AdministratorLibraryCredit, libraryCreditViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="libraryCreditDetailViewModel">The library credit detail view model.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult ChangeStatus(int companyId, LibraryCreditDetailViewModel libraryCreditDetailViewModel)
        {
            if (companyId > 0 && libraryCreditDetailViewModel != null && libraryCreditDetailViewModel.Id > 0)
            {
                var libraryCredit = Mapper.Map<LibraryCreditDetailViewModel, LibraryCredit>(libraryCreditDetailViewModel);
                libraryCredit.CompanyId = companyId;
                libraryCredit.AddedBy = SessionManager.UserId ?? 0;
                LibraryCreditService.ChangeStatus(libraryCredit);
                return Json(libraryCredit.IsEnabled, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the library credit.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="libraryCreditDetailViewModel">The library credit detail view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveLibraryCredit(int companyId, LibraryCreditDetailViewModel libraryCreditDetailViewModel)
        {
            if (companyId > 0 && libraryCreditDetailViewModel != null)
            {
                var saveLibraryCreditResponseViewModel = new SaveLibraryCreditResponseViewModel();
                if (string.IsNullOrWhiteSpace(libraryCreditDetailViewModel.CreditStartDate) || (!string.IsNullOrWhiteSpace(libraryCreditDetailViewModel.CreditStartDate) && !ValidateDate(libraryCreditDetailViewModel.CreditStartDate)))
                {
                    return SetInvalidDateStatus(saveLibraryCreditResponseViewModel, TextResources.LibraryCreditInvalidDataSubMessage);
                }
                if (string.IsNullOrWhiteSpace(libraryCreditDetailViewModel.CreditEndDate) || (!string.IsNullOrWhiteSpace(libraryCreditDetailViewModel.CreditEndDate) && !ValidateDate(libraryCreditDetailViewModel.CreditEndDate)))
                {
                    return SetInvalidDateStatus(saveLibraryCreditResponseViewModel, TextResources.LibraryCreditInvalidDataSubMessage);
                }
                if (!IsValidDate(libraryCreditDetailViewModel.CreditStartDate, libraryCreditDetailViewModel.CreditEndDate))
                {
                    return SetInvalidDateStatus(saveLibraryCreditResponseViewModel, TextResources.LibraryCreditInvalidDataSubMessage);
                }
                var endDate = DateTime.ParseExact(libraryCreditDetailViewModel.CreditEndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                if (endDate < DateTime.Today)
                {
                    return SetInvalidDateStatus(saveLibraryCreditResponseViewModel, TextResources.LibraryCreditInvalidEndDateSubMessage);
                }
                var decimalRegex = new Regex(LI.Core.Common.RegularExpressions.NumericRegex.Decimal, RegexOptions.None, TimeSpan.FromSeconds(60));
                if (libraryCreditDetailViewModel.Amount <= 0 || !decimalRegex.IsMatch(libraryCreditDetailViewModel.Amount.ToString(CultureInfo.InvariantCulture)))
                {
                    return SetInvalidDateStatus(saveLibraryCreditResponseViewModel, TextResources.LibraryCreditInvalidAmountSubMessage);
                }
                var libraryCredit = Mapper.Map<LibraryCreditDetailViewModel, LibraryCredit>(libraryCreditDetailViewModel);
                libraryCredit.CompanyId = companyId;
                libraryCredit.AddedBy = SessionManager.UserId ?? 0;
                if (!string.IsNullOrWhiteSpace(libraryCreditDetailViewModel.CreditStartDate)) libraryCredit.StartDate = DateTime.ParseExact(libraryCreditDetailViewModel.CreditStartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                if (!string.IsNullOrWhiteSpace(libraryCreditDetailViewModel.CreditEndDate)) libraryCredit.EndDate = DateTime.ParseExact(libraryCreditDetailViewModel.CreditEndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                var status = LibraryCreditService.Add(libraryCredit);
                saveLibraryCreditResponseViewModel.Status = status;
                return Json(saveLibraryCreditResponseViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }


        /// <summary>
        /// Saves the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveLibraryBookCollectionAccess(int? companyId, LibraryBookCollectionSaveRequestViewModel saveRequestViewModel)
        {
            if (companyId.HasValue && companyId.Value > 0 && saveRequestViewModel != null)
            {
                var saveResponse = new LibraryBookCollectionSaveAccessResponseViewModel();
                var request = new LibraryBookCollectionAccessSaveRequest
                {
                    CompanyId = companyId.Value,
                    Publisher = saveRequestViewModel.Publisher,
                    LogOnUserId = SessionManager.UserId ?? 0
                };
                if (saveRequestViewModel.LibraryCollectionsAccess != null && saveRequestViewModel.LibraryCollectionsAccess.Count > 0)
                {
                    request.LibraryCollectionsAccess.AddRange(saveRequestViewModel.LibraryCollectionsAccess.Select(x => new LibraryCollectionAccess { IsExtendLicense = x.IsExtendLicense, PublicationTitleId = x.PublicationTitleId, License = x.License, SiteId = x.SiteId }).ToList());
                }
                var status = LibraryBookCollectionService.SaveLibraryBookCollectionAccess(request);
                if (string.Equals(status, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    saveResponse.Status = status;
                }
                else if (string.Equals(status, AccessRightResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                return Json(saveResponse, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the library book access collection.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book access collection view 
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadLibraryBookCollectionAccess(int? companyId, string publisher)
        {
            if (!string.IsNullOrWhiteSpace(publisher) && companyId.HasValue)
            {
                var libraryBookCollectionAccessViewModel = new LibraryBookCollectionAccessViewModel
                {
                    Publisher = publisher,
                    CompanyId = companyId.Value
                };

                return PartialView(PartialViewPath.LibraryBookAccessCollection, libraryBookCollectionAccessViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the library book access collection.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book access collection view 
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetLibraryBookCollectionAccess(int? companyId, string publisher)
        {
            if (companyId.HasValue && !string.IsNullOrWhiteSpace(publisher))
            {
                var libraryBookCollectionAccessViewModel = new LibraryBookCollectionAccessViewModel
                {
                    Publisher = publisher
                };
                var libraryBookCollectionsAccessList = LibraryBookCollectionService.GetLibraryBookCollectionAccess(companyId.Value, publisher);
                if (libraryBookCollectionsAccessList != null && libraryBookCollectionsAccessList.Count > 0)
                {
                    libraryBookCollectionAccessViewModel.LibraryBookCollectionsAccess.AddRange(Mapper.Map<ICollection<LibraryBookCollectionAccessDetail>, ICollection<LibraryBookAccessDetailViewModel>>(libraryBookCollectionsAccessList));
                }
                else
                {
                    libraryBookCollectionAccessViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        Message = TextResources.AdminLibraryBookCollectionNotExistMessage,
                        MessageType = MessageType.Warning
                    };
                }
                return Json(libraryBookCollectionAccessViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the publisher by isbn.
        /// </summary>
        /// <param name="isbnNumber">The isbn number.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        public ActionResult GetPublisherByIsbn(string isbnNumber)
        {
            var response = new JsonResponse();
            var isbnRegex = new Regex(LI.Core.Common.RegularExpressions.NumericRegex.IsbnNumber, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (isbnRegex.IsMatch(isbnNumber))
            {
                var publisher = DigibiebAccessRightsService.GetPublisherByIsbn(isbnNumber);
                if (!string.IsNullOrWhiteSpace(publisher))
                {
                    response.Success = true;
                    response.Data = publisher;
                }
                else
                {
                    response.Message = TextResources.NoResultFound;
                }
            }
            else
            {
                response.Message = TextResources.InvalidISBNNumberMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the name of the fields.
        /// </summary>
        /// <returns></returns>
        private static IEnumerable<string> GetFieldsName()
        {
            var lstField = new List<string> { Isbn, Title, Publisher, LI.Core.Common.Constants.SubSiteCode.LegalIntelligence, LI.Core.Common.Constants.SubSiteCode.PublicIntelligence, LI.Core.Common.Constants.SubSiteCode.TaxIntelligence, License };
            return lstField;
        }

        /// <summary>
        /// Gets the name of the must exist field.
        /// </summary>
        /// <returns>Returns mandatory field names.</returns>
        private static IEnumerable<string> GetMustExistFieldsName()
        {
            var lstField = new List<string> { Isbn, License };
            return lstField;
        }

        /// <summary>
        /// Reads the digibieb access code.
        /// </summary>
        /// <param name="fileData">The file data.</param>
        /// <returns>
        /// Returns all data from csv file
        /// </returns>
        private static ICollection<ImportDigibiebAccessCodesViewModel> ReadDigibiebAccessCode(CsvReader fileData)
        {
            var digibiebAccessCodes = new List<ImportDigibiebAccessCodesViewModel>();
            while (fileData.ReadNextRecord())
            {
                var isAllow = false;
                var importUserDetailsViewModel = new ImportDigibiebAccessCodesViewModel();
                for (int i = 0; i <= fileData.FieldCount - 1; i++)
                {
                    if (!string.IsNullOrWhiteSpace(fileData[i]))
                    {
                        FillDigibiebAccessCode(importUserDetailsViewModel, fileData, i);
                        isAllow = true;
                    }
                }
                if (isAllow)
                {
                    digibiebAccessCodes.Add(importUserDetailsViewModel);
                }
            }
            return digibiebAccessCodes;
        }

        /// <summary>
        /// Gets the import digibieb access codes view model.
        /// </summary>
        /// <param name="importUserDetailsViewModel">The import user details view model.</param>
        /// <param name="fileData">The file data.</param>
        /// <param name="i">The i.</param>
        private static void FillDigibiebAccessCode(ImportDigibiebAccessCodesViewModel importUserDetailsViewModel, CsvReader fileData, int i)
        {
            switch (fileData.Columns[i].Name)
            {
                case Title:
                    importUserDetailsViewModel.Title = fileData[i];
                    break;
                case Publisher:
                    importUserDetailsViewModel.Publisher = fileData[i];
                    break;
                case Isbn:
                    importUserDetailsViewModel.Isbn = fileData[i];
                    break;
                case LI.Core.Common.Constants.SubSiteCode.LegalIntelligence:
                    SetSubSiteCode(importUserDetailsViewModel, fileData, i, LI.Core.Common.Constants.SubSiteCode.LegalIntelligence);
                    break;
                case LI.Core.Common.Constants.SubSiteCode.PublicIntelligence:
                    SetSubSiteCode(importUserDetailsViewModel, fileData, i, LI.Core.Common.Constants.SubSiteCode.PublicIntelligence);
                    break;
                case LI.Core.Common.Constants.SubSiteCode.TaxIntelligence:
                    SetSubSiteCode(importUserDetailsViewModel, fileData, i, LI.Core.Common.Constants.SubSiteCode.TaxIntelligence);
                    break;
                case License:
                    int license;
                    importUserDetailsViewModel.License = int.TryParse(fileData[i], out license) && license != 0 ? license : throw new MalformedCsvException("Invalid Value !");
                    break;
            }
        }

        /// <summary>
        /// Sets the sub site code.
        /// </summary>
        /// <param name="importUserDetailsViewModel">The import user details view model.</param>
        /// <param name="fileData">The file data.</param>
        /// <param name="rowNumber">The row number.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <exception cref="MalformedCsvException">Invalid Value !</exception>
        private static void SetSubSiteCode(ImportDigibiebAccessCodesViewModel importUserDetailsViewModel, CsvReader fileData, int rowNumber, string subSiteCode)
        {
            if (int.TryParse(fileData[rowNumber], out int subsiteId))
            {
                if (subsiteId > 0)
                {
                    importUserDetailsViewModel.SubSiteCodes.Add(subSiteCode);
                }
            }
            else
            {
                throw new MalformedCsvException("Invalid Value !");
            }
        }

        /// <summary>
        /// Determines whether provided csv file is valid or not .
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns></returns>
        private static FrontEndActionMessageViewModel IsValidFile(HttpPostedFileBase file)
        {
            FrontEndActionMessageViewModel frontEndActionMessageViewModel = null;

            if (!string.IsNullOrWhiteSpace(file.FileName) && !string.Equals(Path.GetExtension(file.FileName), FileExtension.Csv, StringComparison.OrdinalIgnoreCase))
            {
                frontEndActionMessageViewModel = GetMessage(InvalidFileType);
            }
            return frontEndActionMessageViewModel;
        }

        /// <summary>
        /// Saves digibieb access code for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns save company access right response
        /// </returns>
        private string SaveForCompany(int? companyId, LibraryAccessRightRequestViewModel saveRequestViewModel)
        {
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = companyId ?? 0, CompanyAdminId = SessionManager.UserId ?? 0 };
            requestData.BookAccess.AddRange(saveRequestViewModel.BookAccess);
            if (saveRequestViewModel.BookContracts.HasItem())
            {
                var books = new List<BookContract>();
                foreach (var bookContract in saveRequestViewModel.BookContracts)
                {
                    var book = new BookContract
                    {
                        Publisher = bookContract.Publisher,
                        License = bookContract.License,
                        IsApply = bookContract.IsApply
                    };
                    if (bookContract.StartDate != null) book.StartDate = DateTime.ParseExact(bookContract.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    if (bookContract.EndDate != null) book.EndDate = DateTime.ParseExact(bookContract.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    books.Add(book);
                }
                requestData.BookContracts.AddRange(books);
            }
            if (saveRequestViewModel.CompanyAccessCodes.HasItem())
            {
                foreach (var item in saveRequestViewModel.CompanyAccessCodes)
                {
                    var book = new CompanyAccessCode
                    {
                        CompanyId = companyId ?? 0,
                        Id = item.Id,
                        SubSiteId = item.SubSiteId,
                        HasAccessToAll = true,
                        IsExcluded = item.IsExcluded,
                        PublisherName = item.PublisherName,
                        PublicationTitleName = item.PublicationTitleName
                    };
                    requestData.AccessCodes.Add(book);
                }
            }
            if (saveRequestViewModel.BookLicenses.HasItem())
            {
                foreach (var bookLicense in saveRequestViewModel.BookLicenses)
                {
                    var book = new BookLicense
                    {
                        CompanyId = companyId ?? 0,
                        License = bookLicense.License,
                        ExtendLicense = bookLicense.ExtendLicense,
                        IsExcluded = bookLicense.IsExcluded,
                        SourceId = bookLicense.SourceId
                    };
                    requestData.BookLicenses.Add(book);
                }
            }

            return DigibiebAccessRightsService.SaveDigibiebAccessCodes(requestData);
        }

        /// <summary>
        /// Gets the message.
        /// </summary>
        /// <param name="actionType">Type of the action.</param>
        /// <returns>
        /// Returns Front end action message view model
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static FrontEndActionMessageViewModel GetMessage(string actionType)
        {
            FrontEndActionMessageViewModel frontEndActionMessageViewModel = null;
            switch (actionType)
            {
                case NoAccessCode:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminAccessRightNoAccessCodeAssignedMessage };
                    break;
                case InvalidFileFormat:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminDigibiebImportInvalidFormat };
                    break;
                case AccessRightSave:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminAccessRightSaveMessage };
                    break;
                case InvalidFileType:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminDigibiebImportInvalidFileType };
                    break;
                case UploadSuccessfully:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminDigibiebUploadSuccessfully };
                    break;
                case MandatoryFieldMissing:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminDigibiebMandatoryFieldMissing };
                    break;
                case ImportNoData:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminDigibiebImportNoData };
                    break;
                case InvalidData:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData };
                    break;
                case InvalidIsbn:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminDigibiebImportInvalidIsbn };
                    break;
                case InvalidHeader:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminDigibiebImportInvalidHeader };
                    break;
            }
            return frontEndActionMessageViewModel;
        }

        /// <summary>
        /// Imports the digibieb access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="importOption">The import option.</param>
        /// <returns>
        /// Return status with Non-license and non-Isbn data
        /// </returns>
        private ImportDigibiebAccessResponse ImportDigibiebAccess(int? companyId, ICollection<ImportDigibiebAccessCodesViewModel> accessCodes, string importOption)
        {
            var importDigibiebAccessViewModel = new ImportDigibiebAccessViewModel
            {
                LogOnUserId = SessionManager.UserId ?? 0,
                CompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId ?? 0,
                ImportOption = importOption
            };
            importDigibiebAccessViewModel.DigibiebImportItems.AddRange(accessCodes.DistinctBy(x => x.Isbn).ToList());
            var importDigibiebAccess = Mapper.Map<ImportDigibiebAccessViewModel, ImportDigibiebAccessRequest>(importDigibiebAccessViewModel);
            return DigibiebAccessRightsService.ImportAccess(importDigibiebAccess);
        }

        /// <summary>
        /// Sets the invalid date status.
        /// </summary>
        /// <param name="saveResponse">The save response.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.FrontEndActionMessageViewModel.set_Message(System.String)")]
        private JsonResult SetInvalidDateStatus(SaveAccessRightResponseViewModel saveResponse)
        {
            saveResponse.Status = ResponseStatus.InvalidContractDate;
            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminBookContractInvalidDataMessage + ", " + TextResources.AdminBookContractInvalidDataSubMessage };
            saveResponse.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            return Json(saveResponse, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sets the invalid date status.
        /// </summary>
        /// <param name="saveResponse">The save response.</param>
        /// <param name="subMessage">The sub message.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.FrontEndActionMessageViewModel.set_Message(System.String)")]
        private JsonResult SetInvalidDateStatus(SaveLibraryCreditResponseViewModel saveResponse, string subMessage)
        {
            saveResponse.Status = ResponseStatus.Invalid;
            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.LibraryCreditInvalidDataMessage + ", " + subMessage };
            saveResponse.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            return Json(saveResponse, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Determines whether specified dates is valid or not.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <returns>
        /// true when start date is greater then end date
        /// </returns>
        private static bool IsValidDate(string start, string end)
        {
            var valid = true;
            if (!string.IsNullOrWhiteSpace(start) && !string.IsNullOrWhiteSpace(end))
            {
                var startDate = DateTime.ParseExact(start, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                var endDate = DateTime.ParseExact(end, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                valid = (startDate - endDate).TotalDays <= 0;
            }
            return valid;
        }

        /// <summary>
        /// Validates the date.
        /// </summary>
        /// <param name="dateValue">The date value.</param>
        /// <returns>Return true if date is valid.</returns>
        private static bool ValidateDate(string dateValue)
        {
            return DateTime.TryParseExact(dateValue, DateFormat.InputDateFormat, null, DateTimeStyles.None, out _);
        }

        /// <summary>
        /// Gets the import options.
        /// </summary>
        /// <returns>
        /// Returns i collection
        /// </returns>
        private static ICollection<SelectListItem> GetImportOptions()
        {
            return new Collection<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.DropDownSelectText,
                    Value = string.Empty,
                    Selected = true
                },
                new SelectListItem
                {
                    Text = TextResources.AdminDigibiebLibraryConverter,
                    Value = DigibiebAddedFromType.Access
                },
                new SelectListItem
                {
                    Text = TextResources.AdminDigibiebYearPackage,
                    Value = DigibiebAddedFromType.AnnualPackage
                }
            };
        }

        #endregion
    }
}