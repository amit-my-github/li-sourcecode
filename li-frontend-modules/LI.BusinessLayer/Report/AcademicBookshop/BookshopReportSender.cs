using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.Report;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net.Mail;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report sender class.
    /// </summary>
    public class BookshopReportSender : BusinessBase, IBookshopReportSender
    {
        #region Member variables

        /// <summary>
        /// The event producer
        /// </summary>
        private readonly IEventProducer _eventProducer;

        /// <summary>
        /// The bookshop report sender unit of work
        /// </summary>
        private readonly IBookshopReportSenderUnitOfWork _bookshopReportSenderUnitOfWork;

        /// <summary>
        /// The bookshop report excel generator
        /// </summary>
        private readonly IBookshopReportExcelGenerator _bookshopReportExcelGenerator;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The bookshop chart data provider
        /// </summary>
        private readonly IBookshopChartDataProvider _bookshopChartDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="bookshopReportSenderUnitOfWork">The bookshop report sender unit of work.</param>
        /// <param name="bookshopReportExcelGenerator">The bookshop report excel generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="bookshopChartDataProvider">The bookshop chart data provider.</param>
        public BookshopReportSender(string subSiteCode, IEventProducer eventProducer, IBookshopReportSenderUnitOfWork bookshopReportSenderUnitOfWork, IBookshopReportExcelGenerator bookshopReportExcelGenerator, IMailManager mailManager, IBookshopChartDataProvider bookshopChartDataProvider)
        {
            _eventProducer = eventProducer;
            _bookshopReportSenderUnitOfWork = bookshopReportSenderUnitOfWork;
            _bookshopReportExcelGenerator = bookshopReportExcelGenerator;
            _mailManager = mailManager;
            _bookshopChartDataProvider = bookshopChartDataProvider;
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
            _mailManager.SubSiteCode = subSiteCode;
            _bookshopReportExcelGenerator.SubSiteCode = subSiteCode;
            _bookshopChartDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _eventProducer.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _bookshopReportExcelGenerator.UiCultureCode = uiCultureCode;
            _bookshopChartDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="bookshopTransactionReportRequest">The bookshop transaction report request.</param>
        public void SendChartData(BookshopTransactionReportRequest bookshopTransactionReportRequest)
        {
            var data = Mapper.Map<BookshopTransactionReportRequest, ExportBookshopTransactionReportEvent>(bookshopTransactionReportRequest);
            _eventProducer.Produce(ExportReportName.BookshopTransactionReport, ExportReportRoutingKey.GetKey(ExportReportName.BookshopTransactionReport), data);
        }

        /// <summary>
        /// Sends the specified bookshop transaction report request.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        public void Send(BookshopReportRequest bookshopReportRequest)
        {
            if (bookshopReportRequest != null)
            {
               var request = Mapper.Map<BookshopReportRequest, Data.Repository.AcademicBookshop.BookshopReportRequest>(bookshopReportRequest);
                _bookshopReportSenderUnitOfWork.BookshopOrderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var bookshopTransactionDetails = _bookshopReportSenderUnitOfWork.BookshopOrderRepository.GetBookshopTransactionDetails(request, 0, 0);
                var bookshopReportData = new BookshopReportData();
                if (bookshopTransactionDetails.HasData())
                {
                    foreach (DataRow dataRow in bookshopTransactionDetails.Tables[0].Rows)
                    {
                        var orderStatus = string.Empty;
                        switch (dataRow.Field<string>("OrderStatus"))
                        {
                            case BookshopOrderStatus.SuccessWithPaymentConfirmationPending:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.SuccessPaymentConfirmationPending, UiCultureCode);
                                break;
                            case BookshopOrderStatus.SuccessWithPaymentConfirmed:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.SuccessPaymentConfirmed, UiCultureCode);
                                break;
                            case BookshopOrderStatus.Pending:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.Pending, UiCultureCode);
                                break;
                            case BookshopOrderStatus.Cancel:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.Canceled, UiCultureCode);
                                break;
                            case BookshopOrderStatus.AccessRevoked:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.OrderStatusAccessRevoked, UiCultureCode);
                                break;
                            case BookshopOrderStatus.Fail:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.Failed, UiCultureCode);
                                break;
                        }
                        var shopTransactionDetail = new BookshopTransactionDetails
                        {
                            UserId = dataRow.Field<int>("UserId"),
                            FormattedOrderDate = CultureHelper.GetShortDate(UiCultureCode, dataRow.Field<DateTime>("OrderDate")),
                            CompanyName = dataRow.Field<string>("CompanyName"),
                            FullName = dataRow.Field<string>("FullName"),
                            EmailAddress = dataRow.Field<string>("EmailAddress"),
                            CustomerOrderReference = dataRow.Field<string>("CustomerOrderReference"),
                            BookTitle = dataRow.Field<string>("ProductName"),
                            Publisher = dataRow.Field<string>("Publisher"),
                            Isbn = dataRow.Field<string>("ProductId"),
                            BookPrice = CultureHelper.FormatNumber(UiCultureCode, dataRow.Field<decimal>("ProductPrice"), 2),
                            OrderTotal = CultureHelper.FormatNumber(UiCultureCode, dataRow.Field<decimal>("OrderTotal"), 2),
                            OrderStatus = orderStatus,
                            OrderCurrency = dataRow.Field<string>("OrderCurrency")
                        };
                        bookshopReportData.BookshopTransactionDetails.Add(shopTransactionDetail);
                    }
                    if (bookshopTransactionDetails.Tables.Count > 0 && bookshopTransactionDetails.Tables[1].Rows.Count > 0)
                    {
                        bookshopReportData.TotalRows = bookshopTransactionDetails.Tables[1].Rows[0].Field<int>("TotalRows");
                    }
                }
                var reportData = _bookshopReportExcelGenerator.GetReportData(bookshopReportData);
                SendBookshopMail(bookshopReportRequest, reportData, FormattableString.Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.ShopTransactionReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
            }
        }

        /// <summary>
        /// Sends the shop purchase report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        public void SendBookshopReportData(BookshopReportDataRequest bookshopReportDataRequest)
        {
            var data = Mapper.Map<BookshopReportDataRequest, ExportBookshopReportEvent>(bookshopReportDataRequest);
            _eventProducer.Produce(ExportReportName.BookshopReport, ExportReportRoutingKey.GetKey(ExportReportName.BookshopReport), data);
        }

        /// <summary>
        /// Sends the shop purchase report.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report request.</param>
        public void SendShopPurchaseReport(BookshopReportDataRequest bookshopReportDataRequest)
        {
            if (bookshopReportDataRequest != null)
            {
                var bookshopPurchaseStatistics = _bookshopChartDataProvider.GetShopPurchaseReportData(bookshopReportDataRequest);
                var reportData = _bookshopReportExcelGenerator.GetShopPurchaseReportData(bookshopReportDataRequest, bookshopPurchaseStatistics);
                SendBookshopReportMail(bookshopReportDataRequest, reportData, FormattableString.Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.ShopPurchasesReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
            }
        }

        /// <summary>
        /// Sends the shop earning report.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        public void SendShopEarningReport(BookshopReportDataRequest bookshopReportDataRequest)
        {
            if (bookshopReportDataRequest != null)
            {
                var bookshopEarningStatistics = _bookshopChartDataProvider.GetShopEarningReportData(bookshopReportDataRequest);
                var reportData = _bookshopReportExcelGenerator.GetShopEarningReportData(bookshopReportDataRequest, bookshopEarningStatistics);
                SendMail(bookshopReportDataRequest.ExportedBy, reportData, string.Format(CultureInfo.InvariantCulture, "{0}: {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.ShopEarningReportTitle, UiCultureCode), DateTime.Now.ToString(DateFormat.YearMonthDayHourMinuteWithSpace, CultureInfo.InvariantCulture)));
            }
        }

        /// <summary>
        /// Sends the teacher questionnaire report data.
        /// </summary>
        /// <param name="bookshopTeacherQuestionnaireReportRequest">The bookshop teacher questionnaire report request.</param>
        public void SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest bookshopTeacherQuestionnaireReportRequest)
        {
            var data = Mapper.Map<BookshopTeacherQuestionnaireReportRequest, ExportBookshopTeacherQuestionnaireReportEvent>(bookshopTeacherQuestionnaireReportRequest);
            _eventProducer.Produce(ExportReportName.BookshopTeacherQuestionnaireReport, ExportReportRoutingKey.GetKey(ExportReportName.BookshopTeacherQuestionnaireReport), data);
        }

        /// <summary>
        /// Sends the teacher questionnaire report.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        public void SendTeacherQuestionnaireReport(BookshopReportRequest bookshopReportRequest)
        {
            if (bookshopReportRequest != null)
            {
                _bookshopReportSenderUnitOfWork.BookshopBookPurchaseQuestionnaireRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var bookshopTeacherQuestionnaireDetails = _bookshopReportSenderUnitOfWork.BookshopBookPurchaseQuestionnaireRepository.GetBookshopTeacherQuestionnaireDetails(bookshopReportRequest.StartDate, bookshopReportRequest.EndDate, 0, 0);
                if (bookshopTeacherQuestionnaireDetails.HasData())
                {
                    var bookshopQuestionnaireReportData = new BookshopQuestionnaireReportData();
                    foreach (DataRow dataRow in bookshopTeacherQuestionnaireDetails.Tables[0].Rows)
                    {
                        var bookshopTeacherQuestionnaire = new BookshopTeacherQuestionnaireDetails
                        {
                            UserId = dataRow.Field<int>("UserId"),
                            FullName = dataRow.Field<string>("FullName"),
                            EmailAddress = dataRow.Field<string>("EmailAddress"),
                            CompanyName = dataRow.Field<string>("CompanyName"),
                            Question = BookshopReportUtility.GetQuestion(dataRow.Field<string>("QuestionCode"), UiCultureCode),
                            Answer = dataRow.Field<string>("Answer"),
                            ProductId = dataRow.Field<string>("ProductId"),
                            ProductName = dataRow.Field<string>("ProductName"),
                            Publisher = dataRow.Field<string>("Publisher"),
                            DateAdded = dataRow.Field<DateTime>("DateAdded").ToString(DateFormat.DateTimeWithMilliseconds, CultureInfo.InvariantCulture)
                        };
                        bookshopQuestionnaireReportData.BookshopTeacherQuestionnaireDetails.Add(bookshopTeacherQuestionnaire);
                    }
                    if (bookshopTeacherQuestionnaireDetails.Tables.Count > 0 && bookshopTeacherQuestionnaireDetails.Tables[1].Rows.Count > 0)
                    {
                        bookshopQuestionnaireReportData.TotalRows = bookshopTeacherQuestionnaireDetails.Tables[1].Rows[0].Field<int>("TotalRows");
                    }
                    var reportData = _bookshopReportExcelGenerator.GetTeacherQuestionnaireReportData(bookshopQuestionnaireReportData);
                    SendBookshopMail(bookshopReportRequest, reportData, string.Format(CultureInfo.InvariantCulture, "{0}: {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireReportTitle, UiCultureCode), DateTime.Now.ToString(DateFormat.YearMonthDayHourMinuteWithSpace, CultureInfo.InvariantCulture)));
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
                ToEmail = _bookshopReportSenderUnitOfWork.AppUserRepository.GetEmailByUserId(exportedBy),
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
        /// Sends the bookshop transaction mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendBookshopMail(BookshopReportRequest request, byte[] reportData, string fileName)
        {
            if (!request.IsScheduledReportRequest)
            {
                request.Email.Clear();
                request.Email.Add(_bookshopReportSenderUnitOfWork.AppUserRepository.GetEmailByUserId(request.ExportedBy));
            }
            foreach (var toEmail in request.Email)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
                var messageText = request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName, request.StartDate, request.EndDate, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode);
                var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText }, { Core.Common.Constants.Placeholder.MessageText, messageText } };
                _mailManager.Subject = fileName;
                using (var stream = new MemoryStream(reportData))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
        }

        /// <summary>
        /// Sets the subject text.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns subject text
        /// </returns>
        private string SetSubjectText(string scheduleType, string fileName)
        {
            var subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeWeekly, UiCultureCode), fileName);
            if (string.Equals(scheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase))
            {
                subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeMonthly, UiCultureCode), fileName);
            }
            return subjectText;
        }

        /// <summary>
        /// Sends the bookshop report mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendBookshopReportMail(BookshopReportDataRequest request, byte[] reportData, string fileName)
        {
            if (!request.IsScheduledReportRequest)
            {
                request.Email.Clear();
                request.Email.Add(_bookshopReportSenderUnitOfWork.AppUserRepository.GetEmailByUserId(request.ExportedBy));
            }
            foreach (var toEmail in request.Email)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
                var messageText = request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName, request.StartDate, request.EndDate, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode);
                var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText }, { Core.Common.Constants.Placeholder.MessageText, messageText } };
                _mailManager.Subject = fileName;
                using (var stream = new MemoryStream(reportData))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
        }

        #endregion
    }
}
