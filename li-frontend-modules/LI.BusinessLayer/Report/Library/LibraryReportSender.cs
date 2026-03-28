using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Library;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Library report sender class.
    /// </summary>
    public class LibraryReportSender : BusinessBase, ILibraryReportSender
    {
        #region Member variables

        /// <summary>
        /// The event producer
        /// </summary>
        private readonly IEventProducer _eventProducer;

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The library report excel generator
        /// </summary>
        private readonly ILibraryReportExcelGenerator _libraryReportExcelGenerator;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The library report exporter
        /// </summary>
        private readonly ILibraryReportExporter _libraryReportExporter;

        /// <summary>
        /// The library report data provider
        /// </summary>
        private readonly ILibraryReportDataProvider _libraryReportDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryReportSender"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="libraryReportExcelGenerator">The library report excel generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="libraryReportExporter">The library report exporter.</param>
        /// <param name="libraryReportDataProvider">The library report data provider.</param>
        public LibraryReportSender(string subSiteCode, IEventProducer eventProducer, IDigibiebUnitOfWork digibiebUnitOfWork, ILibraryReportExcelGenerator libraryReportExcelGenerator, IMailManager mailManager, ILibraryReportExporter libraryReportExporter, ILibraryReportDataProvider libraryReportDataProvider)
        {
            _eventProducer = eventProducer;
            _digibiebUnitOfWork = digibiebUnitOfWork;
            _libraryReportExcelGenerator = libraryReportExcelGenerator;
            _mailManager = mailManager;
            _libraryReportExporter = libraryReportExporter;
            _libraryReportDataProvider = libraryReportDataProvider;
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
            _eventProducer.SubSiteCode = subSiteCode;
            _libraryReportExcelGenerator.SubSiteCode = subSiteCode;
            _libraryReportExporter.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _libraryReportDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _eventProducer.UiCultureCode = uiCultureCode;
            _libraryReportExcelGenerator.UiCultureCode = uiCultureCode;
            _libraryReportExporter.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _libraryReportDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the library book sales statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendReportData(LibraryReportRequest request)
        {
            var data = Mapper.Map<LibraryReportRequest, ExportLibraryBookTotalUsageReportEvent>(request);
            _eventProducer.Produce(ExportReportName.LibraryBookTotalUsageReport, ExportReportRoutingKey.GetKey(ExportReportName.LibraryBookTotalUsageReport), data);
        }

        /// <summary>
        /// Sends the library book sales statistics report data.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendLibraryBookSalesStatisticsReportData(LibraryBookSalesStatisticsReportRequest request)
        {
            var data = Mapper.Map<LibraryBookSalesStatisticsReportRequest, ExportLibraryBookSalesStatisticsReportEvent>(request);
            _eventProducer.Produce(ExportReportName.LibraryBookSalesStatisticsReport, ExportReportRoutingKey.GetKey(ExportReportName.LibraryBookSalesStatisticsReport), data);
        }

        /// <summary>
        /// Sends the library book sales statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request)
        {
            if (request != null)
            {
                _digibiebUnitOfWork.BookPurchaseRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                SetCompanyIds(request);
                var reportRequest = Mapper.Map<LibraryBookSalesStatisticsReportRequest, Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(request);
                var data = _digibiebUnitOfWork.BookPurchaseRepository.GetLibraryBookSalesStatistics(reportRequest, null);
                if (data.HasData())
                {
                    var reportData = _libraryReportExcelGenerator.GetReportData(data);
                    if (reportData != null && reportData.Length > 0)
                    {
                        SendMail(request.UserId, reportData, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                    }
                }
                else
                {
                    SendMail(request.UserId, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Sends the total usage of library books report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendTotalUsageOfLibraryBooksReport(LibraryReportRequest request)
        {
            if (request != null)
            {
                var export = _libraryReportExporter.GetTotalUsageOfLibraryBooksDataToExport(request);
                if (export != null && export.Length > 0)
                {
                    SendMail(request.UserId, export, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.LILibraryBooksUsageReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
                else
                {
                    SendMail(request.UserId, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.LILibraryBooksUsageReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Sends the shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendShopPurchases(LibraryShopPurchaseReportRequest request)
        {
            var data = Mapper.Map<LibraryShopPurchaseReportRequest, ExportLibraryShopPurchaseReportEvent>(request);
            _eventProducer.Produce(ExportReportName.LibraryShopPurchaseReport, ExportReportRoutingKey.GetKey(ExportReportName.LibraryShopPurchaseReport), data);
        }

        /// <summary>
        /// Sends the shop purchase report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendShopPurchaseReport(LibraryShopPurchaseReportRequest request)
        {
            if (request != null)
            {
                SetCompanyIds(request);
                var shopPurchases = _libraryReportDataProvider.GetShopPurchases(request);
                if (shopPurchases.HasData("PreviousYearShopPurchases") || shopPurchases.HasData("CurrentYearShopPurchases"))
                {
                    var reportData = _libraryReportExcelGenerator.ExportShopPurchases(shopPurchases);
                    if (reportData != null && reportData.Length > 0)
                    {
                        SendMail(request.UserId, reportData, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.ShopPurchasesReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                    }
                }
                else
                {
                    SendMail(request.UserId, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.ShopPurchasesReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendMail(int exportedBy, byte[] reportData, string fileName)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _digibiebUnitOfWork.AppUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, fileName }, { Core.Common.Constants.Placeholder.MessageText, TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode) } };
            _mailManager.Subject = fileName;
            using (var stream = new MemoryStream(reportData))
            {
                mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="fileName">The subject.</param>
        private void SendMail(int exportedBy, string fileName)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _digibiebUnitOfWork.AppUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, fileName } };
            _mailManager.Subject = fileName;
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Sets the company ids.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCompanyIds(LibraryReportRequestModel request)
        {
            if (!request.CompanyIds.HasItem())
            {
                var companyData = _digibiebUnitOfWork.CompanyRepository.GetCompaniesByName(string.Empty, 0, false);
                if (companyData.HasItem())
                {
                    request.CompanyIds.AddRange(companyData.Select(item => item.CompID).ToList());
                }
            }
        }

        #endregion
    }
}
