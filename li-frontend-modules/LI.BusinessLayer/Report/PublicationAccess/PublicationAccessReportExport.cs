using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using ContentType = System.Net.Mime.ContentType;

namespace LI.BusinessLayer.Report.PublicationAccess
{
    /// <summary>
    /// Publication access report export class
    /// </summary>
    public class PublicationAccessReportExport : BusinessBase, IPublicationAccessReportExport
    {
        #region Member variables

        /// <summary>
        /// Gets or sets a value indicating whether this instance of export is requested by publisher admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance of export is requested by publisher admin; otherwise, <c>false</c>.
        /// </value>
        private bool _isExportRequestedByPublisherAdmin;

        /// <summary>
        /// The publication access report unit of work
        /// </summary>
        private readonly IPublicationAccessReportUnitOfWork _publicationAccessReportUnitOfWork;

        /// <summary>
        /// The excel generator
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        /// <summary>
        /// The open bracket
        /// </summary>
        private const string OpenBracket = "(";

        /// <summary>
        /// The close bracket
        /// </summary>
        private const string CloseBracket = ")";

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublicationAccessReportExport class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationAccessReportUnitOfWork">The publication access report unit of work.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public PublicationAccessReportExport(string subSiteCode, IPublicationAccessReportUnitOfWork publicationAccessReportUnitOfWork, IExcelGenerator excelGenerator, IMailManager mailManager, IAppUserRepository appUserRepository)
        {
            _publicationAccessReportUnitOfWork = publicationAccessReportUnitOfWork;
            _excelGenerator = excelGenerator;
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _isExportRequestedByPublisherAdmin = false;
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
            _excelGenerator.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _excelGenerator.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
        }
        
        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the export data.</returns>
        public byte[] Export(PublicationAccessExportRequest request)
        {
            _isExportRequestedByPublisherAdmin = false;
            if (request != null && request.UserId > 0)
            {
                if (request.IsPublisherAdmin)
                {
                    _isExportRequestedByPublisherAdmin = true;
                    request.PublisherId = _publicationAccessReportUnitOfWork.PublisherRepository.GetPublisherByUserId(request.UserId)?.ID ?? 0;
                }
                if (request.PublisherId.HasValue && request.PublisherId.Value > 0)
                {
                    _publicationAccessReportUnitOfWork.PublicationTitleContractRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var companyContactDetail = GetCompanyContractDetail();
                    var publisherName = _publicationAccessReportUnitOfWork.PublisherRepository.GetPublisherName(request.PublisherId.Value);
                    var exportReportData = new ExportReportData {IsPublisherAdminRequest = _isExportRequestedByPublisherAdmin};
                    Parallel.Invoke(
                        () => exportReportData.PaidPublicationAccessDetail.AddRange(GetPaidPublicationAccess(request.PublisherId.Value, publisherName, companyContactDetail)),
                        () => exportReportData.FreePublicationAccessDetail.AddRange(GetFreePublicationAccess(request.PublisherId.Value, publisherName, companyContactDetail))
                    );
                    var response = _excelGenerator.Export(exportReportData);
                    SendPublicationAccessReportToUser(request.UserId, response);
                    return response;
                }
            }
            return new byte[0];
        }

        /// <summary>
        /// Gets the paid publication access.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <param name="companyContractDetail">The company contract detail.</param>
        /// <returns>Returns paid publication access detail</returns>
        private ICollection<PublicationAccessDetail> GetPaidPublicationAccess(int publisherId, string publisherName, ICollection<CompanyDTO> companyContractDetail)
        {
            var readerWriterLockSlim = new ReaderWriterLockSlim();
            var publicationAccessDetail = new List<PublicationAccessDetail>();
            var companyAccessDetail = GetCompanyPublicationAccessDetail(publisherId);
            if (companyAccessDetail.HasItem())
            {
                var publicationTitleContractDetail = _publicationAccessReportUnitOfWork.PublicationTitleContractRepository.GetPublicationTitleContractDetail(publisherId);
                Parallel.ForEach(companyAccessDetail, item =>
                {
                    var companyAccessData = ProcessPaidCompanyAccessData(item, publisherName, companyContractDetail, publicationTitleContractDetail, UiCultureCode);
                    readerWriterLockSlim.EnterWriteLock();
                    try
                    {
                        publicationAccessDetail.Add(companyAccessData);
                    }
                    finally
                    {
                        readerWriterLockSlim.ExitWriteLock();
                    }
                });
            }
            return publicationAccessDetail.OrderBy(item => item.CompanyName).ThenBy(item => item.PublicationTitleName).ToList();
        }

        /// <summary>
        /// Processes the company access detail.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <param name="companyContractDetail">The company contract detail.</param>
        /// <param name="publicationTitleContractDetail">The publication title contract detail.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns publication access detail
        /// </returns>
        private static PublicationAccessDetail ProcessPaidCompanyAccessData(CompanyAccessDTO companyAccess, string publisherName, ICollection<CompanyDTO> companyContractDetail, DataSet publicationTitleContractDetail, string uiCultureCode)
        {
            var accessDetail = new PublicationAccessDetail { PublisherName = publisherName, CompanyName = companyAccess.CompanyName, PublicationTitleName = companyAccess.PublicationTitleName, DisplayCode = string.Equals(companyAccess.PublicationTitleName, companyAccess.DisplayCode, StringComparison.OrdinalIgnoreCase) ? string.Empty : companyAccess.DisplayCode };
            if (publicationTitleContractDetail.HasData())
            {
                accessDetail.PublisherContract = publicationTitleContractDetail.Tables[0].AsEnumerable().Any(contractItem => contractItem.Field<int>("CompID") == companyAccess.CompID && !string.IsNullOrWhiteSpace(contractItem.Field<string>("ContractType"))) ? "All-In" : string.Empty;
            }
            var publicationTitleContractPeriod = GetPublicationTitleContractPeriod(publicationTitleContractDetail, companyAccess.CompID, companyAccess.AccessCodeID);
            accessDetail.Contract = GetContractDetail(companyContractDetail, publicationTitleContractPeriod, companyAccess.CompID, uiCultureCode);
            accessDetail.PublisherContractEndDate = publicationTitleContractPeriod.EndDate.HasValue && DateTime.Compare(DateTime.Now.Date, publicationTitleContractPeriod.EndDate.Value) > 0  ? publicationTitleContractPeriod.EndDate : null;
            return accessDetail;
        }

        /// <summary>
        /// Gets the contract detail.
        /// </summary>
        /// <param name="companyContractDetail">The company contract detail.</param>
        /// <param name="publicationTitleContractPeriod">The publication title contract period.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns contract type
        /// </returns>
        private static string GetContractDetail(IEnumerable<Data.Entity.Company> companyContractDetail, PublicationTitleContractPeriod publicationTitleContractPeriod, int companyId, string uiCultureCode)
        {
            var companyContractItem = companyContractDetail.Where(item => item.CompID == companyId).Select(item => item).FirstOrDefault();
            var companyType = GetCompanyType(companyContractItem, uiCultureCode);
            var contractType = GetContractType(companyContractItem, publicationTitleContractPeriod, uiCultureCode);
            return string.Format(CultureInfo.InvariantCulture, "{0}{1}", companyType, contractType);
        }

        /// <summary>
        /// Gets the type of the company.
        /// </summary>
        /// <param name="companyContractDetail">The company contract detail.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns company type
        /// </returns>
        private static string GetCompanyType(Data.Entity.Company companyContractDetail, string uiCultureCode)
        {
            var companyType = string.Empty;
            if (companyContractDetail != null)
            {
#pragma warning disable IDE0045 // Convert to conditional expression
                if (!string.IsNullOrWhiteSpace(companyContractDetail.PilotType))
                {
                    companyType = string.Equals(companyContractDetail.PilotType, PilotType.Customer, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.CustomerPilot, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.InternalPilot, uiCultureCode);
                }
                else if (companyContractDetail.IsPublisher.HasValue && companyContractDetail.IsPublisher.Value)
                {
                    companyType = TextResourceManager.GetResource(TextResourceKeys.CompanyTypePublisher, uiCultureCode);
                }
                else
                {
                    companyType = TextResourceManager.GetResource(TextResourceKeys.CompanyTypeCustomer, uiCultureCode);
                }
#pragma warning restore IDE0045 // Convert to conditional expression
            }
            return companyType;
        }

        /// <summary>
        /// Gets the type of the contract.
        /// </summary>
        /// <param name="companyContractDetail">The company contract detail.</param>
        /// <param name="publicationTitleContractPeriod">The publication title contract period.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns contract type
        /// </returns>
        private static string GetContractType(Data.Entity.Company companyContractDetail, PublicationTitleContractPeriod publicationTitleContractPeriod, string uiCultureCode)
        {
            var contractStartDate = publicationTitleContractPeriod?.StartDate;
            var contractEndDate = publicationTitleContractPeriod?.EndDate;
            if (!contractStartDate.HasValue && companyContractDetail != null)
            {
                contractStartDate = companyContractDetail.Contract_Start;
            }
            if (!contractEndDate.HasValue && companyContractDetail?.Contract_End != null)
            {
                contractEndDate = companyContractDetail.Contract_End.Value;
            }
            return GetContractText(contractStartDate, contractEndDate, uiCultureCode);
        }

        /// <summary>
        /// Gets the publication title contract period.
        /// </summary>
        /// <param name="publicationTitleContract">The publication title contract.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <returns>
        /// Returns Publication title contract period
        /// </returns>
        private static PublicationTitleContractPeriod GetPublicationTitleContractPeriod(DataSet publicationTitleContract, int companyId, int? accessCodeId)
        {
            var publicationTitleContractPeriod = new PublicationTitleContractPeriod();
            if (publicationTitleContract.HasData() && accessCodeId.HasValue)
            {
                var publicationContractItem = publicationTitleContract.Tables[0].AsEnumerable().Where(item => item.Field<int>("AccessCodeID") == accessCodeId.Value && item.Field<int>("CompID") == companyId).Select(item => item).FirstOrDefault();
                if (publicationContractItem != null)
                {
                    publicationTitleContractPeriod.StartDate = publicationContractItem.Field<DateTime?>("StartDate");
                    publicationTitleContractPeriod.EndDate = publicationContractItem.Field<DateTime?>("Enddate");
                }
            }
            return publicationTitleContractPeriod;
        }

        /// <summary>
        /// Gets the contract text.
        /// </summary>
        /// <param name="contractStartDate">The contract start date.</param>
        /// <param name="contractEndDate">The contract end date.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns contract detail
        /// </returns>
        private static string GetContractText(DateTime? contractStartDate, DateTime? contractEndDate, string uiCultureCode)
        {
#pragma warning disable S3358 // Ternary operators should not be nested
            return contractStartDate.HasValue && DateTime.Compare(DateTime.Now, contractStartDate.Value) < 0
                ? string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", OpenBracket, TextResourceManager.GetResource(TextResourceKeys.NotYetActive, uiCultureCode), CloseBracket)
                : contractEndDate.HasValue && DateTime.Compare(DateTime.Now, contractEndDate.Value) > 0
                ? string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", OpenBracket, TextResourceManager.GetResource(TextResourceKeys.Expired, uiCultureCode), CloseBracket)
                : string.Empty;
#pragma warning restore S3358 // Ternary operators should not be nested
        }

        /// <summary>
        /// Gets the free publication access.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <param name="companyContractDetail">The company contract detail.</param>
        /// <returns>Returns free publication access detail</returns>
        private ICollection<PublicationAccessDetail> GetFreePublicationAccess(int publisherId, string publisherName, ICollection<CompanyDTO> companyContractDetail)
        {
            var publicationAccessDetail = new List<PublicationAccessDetail>();
            if (!_isExportRequestedByPublisherAdmin)
            {
                var readerWriterLockSlim = new ReaderWriterLockSlim();
                var companyAccessDetail = _publicationAccessReportUnitOfWork.PublicationTitleRepository.GetCompanyFreePublicationAccessDetail(publisherId);
                if (companyAccessDetail.HasItem())
                {
                    var publicationTitleContractDetail = _publicationAccessReportUnitOfWork.PublicationTitleContractRepository.GetPublicationTitleContractDetail(publisherId);
                    Parallel.ForEach(companyAccessDetail, item =>
                    {
                        var companyAccessData = new PublicationAccessDetail
                        {
                            PublisherName = publisherName,
                            CompanyName = item.CompanyName,
                            PublicationTitleName = item.PublicationTitleName,
                            DisplayCode = string.Equals(item.PublicationTitleName, item.DisplayCode, StringComparison.OrdinalIgnoreCase) ? string.Empty : item.DisplayCode,
                            Access = TextResourceManager.GetResource(TextResourceKeys.None, UiCultureCode)
                        };
                        var publicationTitleContractPeriod = GetPublicationTitleContractPeriod(publicationTitleContractDetail, item.CompID, null);
                        companyAccessData.Contract = GetContractDetail(companyContractDetail, publicationTitleContractPeriod, item.CompID, UiCultureCode);
                        readerWriterLockSlim.EnterWriteLock();
                        try
                        {
                            publicationAccessDetail.Add(companyAccessData);
                        }
                        finally
                        {
                            readerWriterLockSlim.ExitWriteLock();
                        }
                    });
                }
                return publicationAccessDetail.OrderBy(item => item.CompanyName).ThenBy(item => item.PublicationTitleName).ToList();
            }
            return publicationAccessDetail;
        }

        /// <summary>
        /// Sends the publication access report to user.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="response">The response.</param>
        private void SendPublicationAccessReportToUser(int exportedBy, byte[] response)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.PublicationTitleAccessReport;
            _mailManager.SubSiteCode = SubSiteCode;
            using (var stream = new MemoryStream(response))
            {
                mailData.MailAttachment.Add(new Attachment(stream, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessMailingReportFileName, UiCultureCode) + ".xlsx") { ContentType = new ContentType(Core.Common.Constants.ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Gets the company contract detail.
        /// </summary>
        /// <returns>
        /// Returns company contract detail
        /// </returns>
        private ICollection<CompanyDTO> GetCompanyContractDetail()
        {
            var companyContractDetails = _publicationAccessReportUnitOfWork.CompanyRepository.GetCompanyDetailForPublicationAccessRightsReport().ToList();
            return _isExportRequestedByPublisherAdmin
                ? companyContractDetails.Where(x => string.IsNullOrWhiteSpace(x.PilotType) && (x.IsInternalCompany == null || !x.IsInternalCompany.Value)).ToList()
                : (ICollection<CompanyDTO>)companyContractDetails;
        }

        /// <summary>
        /// Gets the company publication access detail.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns company publication access detail
        /// </returns>
        private ICollection<CompanyAccessDTO> GetCompanyPublicationAccessDetail(int publisherId)
        {
            return _isExportRequestedByPublisherAdmin ? _publicationAccessReportUnitOfWork.PublicationTitleRepository.GetCompanyPublicationAccessForPublisherAdmin(publisherId) : _publicationAccessReportUnitOfWork.PublicationTitleRepository.GetCompanyPublicationAccessDetail(publisherId);
        }

        #endregion
    }
}