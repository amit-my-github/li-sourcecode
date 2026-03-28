using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using BookContract = LI.Data.Entity.BookContract;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Book contract management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookContractManagement" />
    public class BookAccessManager : BusinessBase, IBookAccessManager
    {
        #region Member variables

        /// <summary>
        /// The book contract document provider
        /// </summary>
        private readonly IBookContractDocumentProvider _bookContractDocumentProvider;

        /// <summary>
        /// The book contract unit of work
        /// </summary>
        private readonly IBookContractUnitOfWork _bookContractUnitOfWork;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The book contract mail sender
        /// </summary>
        private readonly IBookContractMailSender _bookContractMailSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookContractManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookContractDocumentProvider">The book contract document provider.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="bookContractUnitOfWork">The book contract unit of work.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="bookContractMailSender">The book contract mail sender.</param>
        public BookAccessManager(string subSiteCode, IBookContractDocumentProvider bookContractDocumentProvider, IAccessCodeCache accessCodeCache, IBookContractUnitOfWork bookContractUnitOfWork, ISubSiteInformation subSiteInformation, ILogger logger, IBookContractMailSender bookContractMailSender)
        {
            _bookContractDocumentProvider = bookContractDocumentProvider;
            _accessCodeCache = accessCodeCache;
            _bookContractUnitOfWork = bookContractUnitOfWork;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
            _bookContractMailSender = bookContractMailSender;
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
            _bookContractDocumentProvider.SubSiteCode = subSiteCode;
            _accessCodeCache.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _bookContractDocumentProvider.UiCultureCode = uiCultureCode;
            _accessCodeCache.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Applies the book contract.
        /// </summary>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string ApplyBookAccess(BatchJobRunData batchJobRunData)
        {
            return ApplyBookContractOperation(batchJobRunData);
        }

        /// <summary>
        /// Applies the book contract operation.
        /// </summary>
        /// <returns>
        /// Returns i collection
        /// </returns>
        private string ApplyBookContractOperation(BatchJobRunData batchJobRunData)
        {
            string status = ResponseStatus.NoDataFound;
            ApplicationLogManager.Logger.Info("ApplyBookContract service process is started");
            var allBookContracts = _bookContractUnitOfWork.BookContractRepository.GetAll();
            if (allBookContracts.HasItem())
            {
                ApplicationLogManager.Logger.Info("Book contracts are found.");
                var companyIds = allBookContracts.Select(x => x.CompanyId).Distinct().ToList();
                var reportData = new List<BookContractDocument>();
                if (companyIds.HasItem())
                {
                    ApplyBookContract(companyIds, allBookContracts, reportData);
                }
                status = _bookContractMailSender.SendMail(reportData, batchJobRunData);
                ApplicationLogManager.Logger.Info(string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? "Email sent with report file" : "Email not sent");
            }
            else
            {
                ApplicationLogManager.Logger.Info("Book contract not found.");
            }
            return status;
        }

        /// <summary>
        /// Applies the book contract.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="allBookContracts">All book contracts.</param>
        /// <param name="reportData">The report data.</param>
        private void ApplyBookContract(List<int> companyIds, ICollection<BookContract> allBookContracts, List<BookContractDocument> reportData)
        {
            foreach (var companyId in companyIds)
            {
                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Started to get un-assigned access codes for company id: {0}", companyId));
                _bookContractUnitOfWork.AccessCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var accessCodeData = _bookContractUnitOfWork.AccessCodeRepository.GetAccessCodesByCompanyId(companyId);
                if (accessCodeData.HasData())
                {
                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} un-assigned access codes found for company id: {1}", accessCodeData.Tables[0].Rows.Count, companyId));
                    var accessCodes = accessCodeData.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")).Distinct().ToList();
                    var solrDocuments = _bookContractDocumentProvider.GetSolrDocuments(accessCodes);
                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} solr documents found for company id: {1}", solrDocuments.Count, companyId));
                    var bookContractDocuments = ParseSolrResult(solrDocuments);
                    Apply(bookContractDocuments, allBookContracts, companyId, accessCodeData, reportData);
                }
                else
                {
                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Un-assigned access codes are not found for company: {0}", companyId));
                }
            }
        }

        /// <summary>
        /// Applies the book contracts.
        /// </summary>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        /// <param name="allBookContracts">All book contracts.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeData">The access code data.</param>
        /// <param name="reportData">The report data.</param>
        private void Apply(ICollection<BookContractDocument> bookContractDocuments, ICollection<BookContract> allBookContracts, int companyId, DataSet accessCodeData, ICollection<BookContractDocument> reportData)
        {
            if (bookContractDocuments.HasItem())
            {
                var bookContracts = allBookContracts.Where(x => x.CompanyId == companyId).ToList();
                var hasExpireCache = false;
                if (bookContracts.HasItem())
                {
                    var liAdminUserId = _bookContractUnitOfWork.AppUserRepository.GetLiAdmin().UserID;
                    foreach (var item in bookContracts)
                    {
                        var documents = bookContractDocuments.Where(x => string.Equals(x.Publisher, item.Publisher, StringComparison.OrdinalIgnoreCase)).ToList();
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} documents found for publisher: {1} and company id: {2}", documents.Count, item.Publisher, companyId));
                        if (documents.HasItem())
                        {
                            var bookContractDocumentData = new List<BookContractDocument>();
                            GetBookContractDocumentData(documents, item, bookContractDocumentData);
                            if (bookContractDocumentData.HasItem())
                            {
                                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Started to assign access for company id: {0}", companyId));
                                var uniqueBookContractDocumentData = bookContractDocumentData.GroupBy(x => x.AccessCode).Select(x => x.First()).ToList();
                                var documentAccessCodes = uniqueBookContractDocumentData.Select(x => x.AccessCode).ToList();
                                var accessCodeIds = accessCodeData.Tables[0].AsEnumerable().Where(dr => documentAccessCodes.Contains(dr.Field<string>("AccessCode"))).ToList();
                                if (accessCodeIds.Count > 0)
                                {
                                    AddCompanyAccess(accessCodeIds.Select(x => x.Field<int>("AccessCodeID")).ToList(), item.CompanyId);
                                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} Access codes assigned for company id: {1}", accessCodeIds.Count, companyId));
                                    AddBookLicense(item.CompanyId, item.License, uniqueBookContractDocumentData.Select(x => x.SourceId).ToList());
                                    AddBookPurchase(uniqueBookContractDocumentData, item.CompanyId, item.License, liAdminUserId);
                                    LogBookPurchaseDetails(uniqueBookContractDocumentData, item.CompanyId, item.License, liAdminUserId);
                                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Ended to assign access for company id: {0}", companyId));
                                    PrepareReportData(uniqueBookContractDocumentData, item.CompanyId, reportData);
                                    hasExpireCache = true;
                                }
                            }
                            else
                            {
                                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Publication date is not in given book contract date range values for company id: {0}", companyId));
                            }
                        }
                    }

                    if (hasExpireCache)
                    {
                        ExpireAccessCodeByCompanyId(companyId);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the book contract document data.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="bookContract">The book contract.</param>
        /// <param name="bookContractDocumentData">The book contract document data.</param>
        private static void GetBookContractDocumentData(ICollection<BookContractDocument> documents, BookContract bookContract, ICollection<BookContractDocument> bookContractDocumentData)
        {
            foreach (var document in documents)
            {
                if (document.PublicationDate.HasValue)
                {
                    bool addDocument = (bookContract.StartDate == null && bookContract.EndDate == null) ||
(bookContract.StartDate.HasValue && bookContract.EndDate == null && document.PublicationDate >= bookContract.StartDate) ||
(bookContract.StartDate == null && bookContract.EndDate.HasValue && document.PublicationDate <= bookContract.EndDate) ||
(bookContract.StartDate.HasValue && bookContract.EndDate.HasValue && document.PublicationDate >= bookContract.StartDate && document.PublicationDate <= bookContract.EndDate);
                    if (addDocument)
                    {
                        bookContractDocumentData.Add(document);
                    }
                }

            }
        }

        /// <summary>
        /// Expires the access code by company identifier.
        /// </summary> 
        /// <param name="companyId">The company identifier.</param>
        private void ExpireAccessCodeByCompanyId(int companyId)
        {
            _accessCodeCache.ExpireCompanyAccessCodeCache(companyId);
            _accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(companyId);
            _accessCodeCache.ExpireCompanyExcludedAccessCodeCache(companyId);
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <returns>
        /// Returns the book contract document list.
        /// </returns>
        private static ICollection<BookContractDocument> ParseSolrResult(ICollection<SolrDocument> solrDocuments)
        {
            var bookContractDocuments = new List<BookContractDocument>();
            if (solrDocuments.HasItem())
            {
                foreach (var item in solrDocuments)
                {
                    var bookContractDocument = new BookContractDocument
                    {
                        AccessCode = item.GetValue<string[]>(SearchIndex.AccessCode).First(y => y.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase)),
                        Publisher = item.GetValue<string>(SearchIndex.Publisher),
                        Source = item.GetValue<string[]>(SearchIndex.Source)[0],
                        SourceId = item.GetValue<int?>(SearchIndex.SourceId),
                    };
                    var price = item.GetValue<float?>(SearchIndex.BookPrice);
                    if (price.HasValue)
                    {
                        bookContractDocument.Price = Convert.ToDecimal(price.Value, CultureInfo.InvariantCulture);
                    }
                    var datePublication = item.GetValue<DateTime?>(SearchIndex.DatePublication);
                    if (datePublication.HasValue)
                    {
                        bookContractDocument.PublicationDate = datePublication.Value.ToUniversalTime().Date;
                    }
                    bookContractDocuments.Add(bookContractDocument);
                }
            }
            return bookContractDocuments;
        }

        /// <summary>
        /// Adds the company access.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <param name="companyId">The company identifier.</param>
        private void AddCompanyAccess(ICollection<int> accessCodeIds, int companyId)
        {
            if (accessCodeIds.HasItem())
            {
                _bookContractUnitOfWork.CompanySiteAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _bookContractUnitOfWork.CompanyAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var subSites = _bookContractUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId);
                var subSiteIds = new List<int>();
                if (subSites.HasData())
                {
                    subSiteIds = subSites.Tables[0].AsEnumerable().Select(x => x.Field<int>("SiteID")).ToList();
                }
                var companyAccesses = new List<CompanyAccess>();
                foreach (var accessCodeId in accessCodeIds)
                {
                    foreach (var subSiteId in subSiteIds)
                    {
                        var companyAccess = new CompanyAccess
                        {
                            AccessCodeID = accessCodeId,
                            CompID = companyId,
                            DateAdded = DateTime.Now,
                            IsAccessToAllUsers = true,
                            IsExcluded = false,
                            IsInactive = false,
                            SiteID = subSiteId
                        };
                        companyAccesses.Add(companyAccess);
                    }
                }
                _bookContractUnitOfWork.CompanyAccessRepository.Add(companyAccesses);
            }
        }

        /// <summary>
        /// Adds the book license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="license">The license.</param>
        /// <param name="sourcesIds">The sources ids.</param>
        private void AddBookLicense(int companyId, int license, ICollection<int?> sourcesIds)
        {
            var bookLicenses = new List<BookLicenseDTO>();
            foreach (var sourceId in sourcesIds)
            {
                var bookLicense = new BookLicenseDTO
                {
                    CompanyId = companyId,
                    SourceId = sourceId,
                    License = license
                };
                bookLicenses.Add(bookLicense);
            }
            _bookContractUnitOfWork.BookLicenseRepository.AddBookLicense(null, bookLicenses);
        }

        /// <summary>
        /// Adds the book purchase.
        /// </summary>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="license">The license.</param>
        /// <param name="liAdminUserId">The li admin user identifier.</param>
        private void AddBookPurchase(ICollection<BookContractDocument> bookContractDocuments, int companyId, int license, int liAdminUserId)
        {
            var bookPurchases = new List<BookPurchase>();
            foreach (var bookContractDocument in bookContractDocuments)
            {
                var bookPurchase = new BookPurchase
                {
                    CompanyId = companyId,
                    Publisher = bookContractDocument.Publisher,
                    License = license,
                    Price = bookContractDocument.Price,
                    PurchasedDate = DateTime.Now,
                    AddedFrom = DigibiebAddedFromType.AccessAllIn,
                    Remarks = DigibiebAccessCodeActionType.Assign,
                    SourceId = bookContractDocument.SourceId,
                    AddedBy = liAdminUserId
                };
                bookPurchases.Add(bookPurchase);
            }
            _bookContractUnitOfWork.BookPurchaseRepository.SaveBooks(bookPurchases);
        }

        /// <summary>
        /// Prepares the report data.
        /// </summary>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="reportData">The report data.</param>
        private void PrepareReportData(ICollection<BookContractDocument> bookContractDocuments, int companyId, ICollection<BookContractDocument> reportData)
        {
            if (bookContractDocuments.HasItem())
            {
                var companyName = _bookContractUnitOfWork.CompanyRepository.GetCompanyNameById(companyId);
                _bookContractUnitOfWork.CompanySiteAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var subSites = _bookContractUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId);
                var subSiteIds = new List<int>();
                if (subSites.HasData())
                {
                    subSiteIds = subSites.Tables[0].AsEnumerable().Select(x => x.Field<int>("SiteID")).ToList();
                }
                foreach (var bookContractDocument in bookContractDocuments)
                {
                    foreach (var subSiteId in subSiteIds)
                    {
                        var report = new BookContractDocument
                        {
                            Publisher = bookContractDocument.Publisher,
                            CompanyName = companyName,
                            AccessCode = bookContractDocument.AccessCode,
                            Price = bookContractDocument.Price,
                            Source = bookContractDocument.Source,
                            SubSiteName = _subSiteInformation.GetSiteById(subSiteId).Name
                        };
                        reportData.Add(report);
                    }
                }
            }
        }

        /// <summary>
        /// Logs the book purchase details.
        /// </summary>
        /// <param name="uniqueBookContractDocuments">The unique book contract documents.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="license">The license.</param>
        /// <param name="liAdminUserId">The li admin user identifier.</param>
        private void LogBookPurchaseDetails(ICollection<BookContractDocument> uniqueBookContractDocuments, int companyId, int license, int liAdminUserId)
        {
            if (uniqueBookContractDocuments != null && uniqueBookContractDocuments.Count > 0)
            {
                foreach (var uniqueBookContractDocumentData in uniqueBookContractDocuments)
                {
                    var logRequestData = new ApplicationUsageLog
                    {
                        EventId = EventType.LibraryBookPurchase,
                        Timestamp = DateTime.Now,
                        ChangesMadeByUserId = liAdminUserId,
                        DocumentSource = uniqueBookContractDocumentData.Source,
                        CompanyId = companyId,
                        Publisher = uniqueBookContractDocumentData.Publisher,
                        BookPurchasedFrom = DigibiebAddedFromType.AccessAllIn,
                        LanguageCode = UiCultureCode,
                        Licenses = license,
                        PreventSubSiteLogging = true,
                        Remarks = "SourceId=" + uniqueBookContractDocumentData.SourceId
                    };
                    _logger.LogApplicationUsage(logRequestData);
                }
            }
        }

        #endregion
    }
}