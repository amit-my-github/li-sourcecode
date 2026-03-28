using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Source;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using ContentType = System.Net.Mime.ContentType;
using ISearchSourceListProvider = LI.BusinessLayer.Search.Source.ISourceListProvider;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Source access right change processor class
    /// </summary>
    public class SourceAccessRightChangeProcessor : BusinessBase, ISourceAccessRightChangeProcessor
    {
        #region Member variables

        /// <summary>
        /// The search source list provider
        /// </summary>
        private readonly ISearchSourceListProvider _sourceListProvider;

        /// <summary>
        /// The source access rights change unit of work
        /// </summary>
        private readonly ISourceAccessRightsChangeUnitOfWork _sourceAccessRightsChangeUnitOfWork;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The source access right change report provider
        /// </summary>
        private readonly ISourceAccessRightChangeReportProvider _sourceAccessRightChangeReportProvider;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAccessRightChangeProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="sourceListProvider">The source list provider.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="sourceAccessRightChangeReportProvider">The source access right change report provider.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="sourceAccessRightsChangeUnitOfWork">The source access rights change unit of work.</param>
        /// <param name="companyRepository">The company repository.</param>
        public SourceAccessRightChangeProcessor(string subSiteCode, ISearchSourceListProvider sourceListProvider, IMailManager mailManager, ISourceAccessRightChangeReportProvider sourceAccessRightChangeReportProvider, ISubSiteInformation subSiteInformation, ISourceAccessRightsChangeUnitOfWork sourceAccessRightsChangeUnitOfWork, ICompanyRepository companyRepository)
        {
            _sourceListProvider = sourceListProvider;
            _mailManager = mailManager;
            _sourceAccessRightChangeReportProvider = sourceAccessRightChangeReportProvider;
            _subSiteInformation = subSiteInformation;
            _sourceAccessRightsChangeUnitOfWork = sourceAccessRightsChangeUnitOfWork;
            _companyRepository = companyRepository;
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
            _sourceListProvider.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _sourceAccessRightChangeReportProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceListProvider.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _sourceAccessRightChangeReportProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the source access right change.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public void ProcessSourceAccessRightChange(int companyId)
        {
            try
            {
                var sourceResponse = GetSources(companyId);
                if (sourceResponse != null && sourceResponse.Sources.HasItem())
                {
                    ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "{0} source access rights data are found for companyid: {1}.", sourceResponse.Sources.Count, companyId));
                    var previousRunId = _sourceAccessRightsChangeUnitOfWork.SourceAccessRightsChangeRepository.GetMaximumRunId(companyId);
                    ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "Previous runid: {0} of companyid: {1}.", previousRunId, companyId));
                    var newRunId = previousRunId + 1;
                    ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "New runid: {0} of companyid: {1}.", newRunId, companyId));
                    ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "Start to add source access rights data into table for companyid: {0}.", companyId));
                    var sourceAccessRightsChanges = sourceResponse.Sources.Select(source => new SourceAccessRightsChange
                    {
                        CompanyId = companyId,
                        Publisher = source.PublisherName,
                        Source = source.DisplayCode,
                        Title = source.Title,
                        RunId = newRunId,
                        DateAdded = DateTime.Now
                    }).ToList();
                    _sourceAccessRightsChangeUnitOfWork.SourceAccessRightsChangeRepository.Add(sourceAccessRightsChanges);
                    ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "End to add source access rights details data into table for companyid: {0}.", companyId));
                    var totalRunIdCount = _sourceAccessRightsChangeUnitOfWork.SourceAccessRightsChangeRepository.GetTotalRunIdCount(companyId);
                    ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "Total runid count: {0} of companyid: {1}.", totalRunIdCount, companyId));
                    if (previousRunId > 0)
                    {
                        CompareSourceAccessRights(companyId, previousRunId, sourceResponse);
                    }
                    if (totalRunIdCount >= SourceAccessRightsChangeReport.NoOfReport)
                    {
                        var minimumRunIds = _sourceAccessRightsChangeUnitOfWork.SourceAccessRightsChangeRepository.GetMinimumRunIds(companyId, totalRunIdCount - SourceAccessRightsChangeReport.NoOfReport);
                        if (minimumRunIds.HasItem())
                        {
                            foreach (var minimumRunId in minimumRunIds)
                            {
                                ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "Minimum runid: {0} of companyid: {1}.", minimumRunId, companyId));
                                ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "Start to delete data for minimum runid: {0} of companyid: {1}.", minimumRunId, companyId));
                                _sourceAccessRightsChangeUnitOfWork.SourceAccessRightsChangeRepository.Delete(minimumRunId, companyId);
                                ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "End to delete data for minimum runid: {0} of companyid: {1}.", minimumRunId, companyId));
                            }
                        }
                    }
                }
                else
                {
                    ApplicationLogManager.WriteLog(LogType.Warning, string.Format(CultureInfo.InvariantCulture, "No found source access rights for companyid: {0}.", companyId));
                }
            }
            catch (Exception exception)
            {
                var extraMessage = string.Format(CultureInfo.InvariantCulture, "Error while processing source access rights change for companyid: {0}.", companyId) + Environment.NewLine;
                if (!exception.Data.Contains("SourceAccessRights"))
                {
                    exception.Data.Add("SourceAccessRights", extraMessage);
                }
                throw;
            }
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Source response
        /// </returns>
        private SourceResponse GetSources(int companyId)
        {
            var sourceRequest = new SourceRequest
            {
                CompanyId = companyId,
                PreventFaceting = true,
                IsCompanyAccessRequested = true
            };
            return _sourceListProvider.GetSources(sourceRequest);
        }

        /// <summary>
        /// Compares the source access rights with previous source access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="previousRunId">The previous run identifier.</param>
        /// <param name="sourceResponse">The source response.</param>
        private void CompareSourceAccessRights(int companyId, long previousRunId, SourceResponse sourceResponse)
        {
            var previousSourceAccessRightsChangeData = _sourceAccessRightsChangeUnitOfWork.SourceAccessRightsChangeRepository.GetSourceAccessRightsChange(previousRunId, companyId);
            ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "{0} previous source access rights data are found for company id: {1}.", previousSourceAccessRightsChangeData.Count, companyId));
            var sourceAccessRightsChangeReportData = new List<SourceAccessRightsChangeDTO>();
            _sourceAccessRightsChangeUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var users = _sourceAccessRightsChangeUnitOfWork.AppUserRepository.GetUsersForSendSourceAccessRightsChangeReport(companyId);
            if (users.HasData())
            {
                var languagePreference = _companyRepository.GetCompanyLanguagePreferenceByUserId(users.Tables[0].Rows[0].Field<int>("UserId"));
                ProcessNewAddedSourceAccessRights(companyId, sourceResponse, previousSourceAccessRightsChangeData, sourceAccessRightsChangeReportData, languagePreference);
                ProcessRemovedSourceAccessRights(companyId, previousSourceAccessRightsChangeData, sourceResponse, sourceAccessRightsChangeReportData, languagePreference);
                if (sourceAccessRightsChangeReportData.HasItem())
                {
                    var accessRightsChangeReportData = _sourceAccessRightChangeReportProvider.SetSolrData(sourceAccessRightsChangeReportData);
                    ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "{0} changes are found for source access rights for company id: {1}.", accessRightsChangeReportData.Count, companyId));
                    ApplicationLogManager.WriteLog(LogType.Info, "Source access rights changes are as below: ");
                    foreach (var sourceAccessRightsChange in accessRightsChangeReportData)
                    {
                        ApplicationLogManager.WriteLog(LogType.Info, string.Format(CultureInfo.InvariantCulture, "Publisher: {0}, Source: {1}, Title: {2}", sourceAccessRightsChange.Publisher, sourceAccessRightsChange.Source, sourceAccessRightsChange.Title));
                    }
                    var fileName = TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightsChangeMailingReportFileNamePrefix, languagePreference) + "_" + DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture) + ".xlsx";
                    var byteArray = _sourceAccessRightChangeReportProvider.SourceAccessRightChangeReportFile(accessRightsChangeReportData, fileName, languagePreference);
                    foreach (var user in users.Tables[0].AsEnumerable())
                    {
                        Send(user, byteArray, fileName, languagePreference);
                    }
                }
            }
            else
            {
                ApplicationLogManager.WriteLog(LogType.Warning, string.Format(CultureInfo.InvariantCulture, "No change found for source access rights for company id: {0}.", companyId));
            }
        }

        /// <summary>
        /// Processes the new added source access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceResponse">The source response.</param>
        /// <param name="previousSourceAccessRightsChangeData">The previous source access rights change data.</param>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void ProcessNewAddedSourceAccessRights(int companyId, SourceResponse sourceResponse, ICollection<SourceAccessRightsChangeDTO> previousSourceAccessRightsChangeData, ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData, string uiCultureCode)
        {
            foreach (var source in sourceResponse.Sources)
            {
                var newSourcesCount = previousSourceAccessRightsChangeData.Count(x => string.Equals(x.Publisher, source.PublisherName, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Source, source.DisplayCode, StringComparison.OrdinalIgnoreCase));
                if (newSourcesCount == 0)
                {
                    var newAddedSource = new SourceAccessRightsChangeDTO
                    {
                        CompanyId = companyId,
                        Publisher = source.PublisherName,
                        Source = source.DisplayCode,
                        Title = source.Title,
                        ChangeType = TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightTitleAdded, uiCultureCode)
                    };
                    sourceAccessRightsChangeReportData.Add(newAddedSource);
                }
            }
        }

        /// <summary>
        /// Processes the removed source access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="previousSourceAccessRightsChangeData">The previous source access rights change data.</param>
        /// <param name="sourceResponse">The source response.</param>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void ProcessRemovedSourceAccessRights(int companyId, IEnumerable<SourceAccessRightsChangeDTO> previousSourceAccessRightsChangeData, SourceResponse sourceResponse, ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData, string uiCultureCode)
        {
            foreach (var previousSource in previousSourceAccessRightsChangeData)
            {
                var removedSourcesCount = sourceResponse.Sources.Count(x => string.Equals(x.PublisherName, previousSource.Publisher, StringComparison.OrdinalIgnoreCase) && string.Equals(x.DisplayCode, previousSource.Source, StringComparison.OrdinalIgnoreCase));
                if (removedSourcesCount == 0)
                {
                    var deletedSource = new SourceAccessRightsChangeDTO
                    {
                        CompanyId = companyId,
                        Publisher = previousSource.Publisher,
                        Source = previousSource.Source,
                        Title = previousSource.Title,
                        ChangeType = TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightTitleDeleted, uiCultureCode)
                    };
                    sourceAccessRightsChangeReportData.Add(deletedSource);
                }
            }
        }

        /// <summary>
        /// Sends method to check valid mail format and send mail to user.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="cultureCode">The culture code.</param>
        private void Send(DataRow userData, byte[] sourceAccessRightsChangeReportData, string fileName, string cultureCode)
        {
            var emailRegex = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            var email = userData.Field<string>("Email");
            if (!string.IsNullOrWhiteSpace(email) && emailRegex.IsMatch(email))
            {
                ApplicationLogManager.WriteLog(LogType.Info, SendMail(sourceAccessRightsChangeReportData, userData, fileName, cultureCode) ? string.Format(CultureInfo.InvariantCulture, "Mail send success for companyid: {0}, userid: {1} and email: {2} with source access rights change report.", userData.Field<int>("CompId"), userData.Field<int>("UserId"), email) : string.Format(CultureInfo.InvariantCulture, "Mail send fail for companyid: {0}, userid: {1} and email: {2}.", userData.Field<int>("CompId"), userData.Field<int>("UserId"), email));
            }
            else
            {
                ApplicationLogManager.WriteLog(LogType.Warning, string.Format(CultureInfo.InvariantCulture, "Email is not valid for companyid: {0}, userid: {1}.", userData.Field<int>("CompId"), userData.Field<int>("UserId")));
            }
        }

        /// <summary>
        /// Sends mail to user with source access rights change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns true if mail send success, otherwise false.
        /// </returns>
        private bool SendMail(byte[] sourceAccessRightsChangeReportData, DataRow userData, string fileName, string cultureCode)
        {
            using (var stream = new MemoryStream(sourceAccessRightsChangeReportData))
            {
                var accessibleSubSites = _sourceAccessRightsChangeUnitOfWork.CompanySiteAccessRepository.GetAccessibleSitesForUser(userData.Field<int>("UserId"));
                var subSiteCode = string.Empty;
                if (accessibleSubSites.HasItem())
                {
                    var subSiteInformation = accessibleSubSites.FirstOrDefault();
                    subSiteCode = subSiteInformation != null ? subSiteInformation.Code : _subSiteInformation.GetDefaultSite().Code;
                }
                _mailManager.SubSiteCode = subSiteCode;
                _mailManager.UiCultureCode = cultureCode;
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = userData.Field<string>("Email"),
                    Cc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode),
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Template.SourceAccessRightsChangeNotification;
                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new ContentType(Core.Common.Constants.ContentType.Excel) });
                _mailManager.SetTemplate();
                return _mailManager.SendMail(mailData);
            }
        }

        #endregion
    }
}
