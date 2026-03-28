using AutoMapper;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using News = LI.Model.BusinessModel.Content.News;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// News management class
    /// </summary>
    public class NewsManagement : BusinessBase, INewsManagement
    {
        #region Member variables

        /// <summary>
        /// The news repository
        /// </summary>
        private readonly INewsRepository _newsRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The authorization
        /// </summary>
        private readonly IAuthorizer _authorization;

        /// <summary>
        /// The news notification mail
        /// </summary>
        private readonly INewsNotificationMail _newsNotificationMail;

        /// <summary>
        /// The news access unit of work
        /// </summary>
        private readonly INewsAccessUnitOfWork _newsAccessUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="newsRepository">The news repository.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="authorization">The authorization.</param>
        /// <param name="newsNotificationMail">The news notification mail.</param>
        /// <param name="newsAccessUnitOfWork">The news access unit of work.</param>
        public NewsManagement(string subSiteCode, INewsRepository newsRepository, ILogger logger, ISubSiteInformation subSiteInformation, IAuthorizer authorization, INewsNotificationMail newsNotificationMail, INewsAccessUnitOfWork newsAccessUnitOfWork)
        {
            _newsRepository = newsRepository;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _authorization = authorization;
            _newsNotificationMail = newsNotificationMail;
            _newsAccessUnitOfWork = newsAccessUnitOfWork;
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
            _logger.SubSiteCode = subSiteCode;
            _authorization.SubSiteCode = subSiteCode;
            _newsNotificationMail.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _authorization.UiCultureCode = uiCultureCode;
            _newsNotificationMail.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns status of operation.</returns>
        public string Delete(int id, int loggedInUserId)
        {
            if (!_authorization.IsAuthorizedToAccessNews(id, loggedInUserId, _newsRepository.GetCompanyIdByNewsId(id)))
            {
                return ResponseStatus.NoAccess;
            }
            _newsAccessUnitOfWork.NewsSecurityRoleRepository.DeleteByNewsId(id);
            _newsAccessUnitOfWork.NewsAccessCodeRepository.DeleteByNewsId(id);
            _newsAccessUnitOfWork.NewsCustomerSegmentRepository.DeleteByNewsId(id);
            _newsAccessUnitOfWork.NewsUserMappingRepository.DeleteByNewsId(id);
            _newsAccessUnitOfWork.NewsLanguageMappingRepository.DeleteByNewsId(id);
            var status = _newsRepository.Delete(id);
            return status ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the news by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId"></param>
        /// <returns>
        /// Returns news data.
        /// </returns>
        public News GetNewsById(int id, int loggedInUserId)
        {
            if (!_authorization.IsAuthorizedToAccessNews(id, loggedInUserId, _newsRepository.GetCompanyIdByNewsId(id)))
            {
                return new News { Status = ResponseStatus.NoAccess };
            }
            var newsData = _newsRepository.GetNewsById(id);
            var news = Mapper.Map<LI.Data.Entity.News, News>(newsData);
            if (news != null)
            {
                news.IsExpired = IsNewsExpired(news.DateAdded, news.ExpiryDays);
                news.SelectedRoles.AddRange(_newsAccessUnitOfWork.NewsSecurityRoleRepository.GetNewsSecurityRoles(id));
                news.SelectedAccessCodes.AddRange(_newsAccessUnitOfWork.NewsAccessCodeRepository.GetNewsAccessCodeIds(id));
                var newsCustomerSegmentIds = _newsAccessUnitOfWork.NewsCustomerSegmentRepository.GetNewsCustomerSegmentIds(id);
                if (newsCustomerSegmentIds.HasItem())
                {
                    news.SelectedCustomerSegments.AddRange(newsCustomerSegmentIds);
                }
                var newsLanguageIds = _newsAccessUnitOfWork.NewsLanguageMappingRepository.GetNewsLanguageMappingIds(id);
                if (newsLanguageIds.HasItem())
                {
                    news.SelectedLanguageCodes.AddRange(newsLanguageIds);
                }
            }
            return news;
        }

        /// <summary>
        /// Saves the specified news.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public NewsResponse Save(News news)
        {
            var response = new NewsResponse();
            if (news == null)
            {
                response.Status = ResponseStatus.NotFound;
                return response;
            }
            if (news.LoggedInUserId > 0)
            {
                var userRoles = _newsAccessUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(news.LoggedInUserId);
                if (!_authorization.IsAuthorizedToAccessNews(news.Id, news.LoggedInUserId, news.CompanyId))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                if (userRoles.Contains(UserRole.CompanyAdministrator))
                {
                    news.IsArchive = false;
                    news.CompanyType = null;
                    news.Category = NewsCategory.News;
                }
                var newsData = Mapper.Map<News, LI.Data.Entity.News>(news);
                var userDetails = GetValidAndInValidUsers(news.UserDetails);
                if (userDetails != null && userDetails.Count > 0)
                {
                    var invalidUsers = userDetails.Where(x => !x.IsValidUser).Select(x => x.Email).ToList();
                    response.InvalidUsers = string.Join(", ", invalidUsers);
                    if (!string.IsNullOrWhiteSpace(response.InvalidUsers))
                    {
                        response.Status = ResponseStatus.InvalidUsers;
                        return response;
                    }
                }
                newsData.DateAdded = DateTime.Now;
                if (newsData.ExpiryDays == -1)
                {
                    newsData.ExpiryDays = null;
                }
                DateTime? newsAddedDate = null;
                if (news.Id.HasValue)
                {
                    var newsInfo = _newsRepository.GetNewsById(news.Id.Value);
                    newsAddedDate = newsInfo.DateAdded;
                    news.IsUploadMethod = newsInfo.IsUploadMethod;
                    newsData.IsUploadMethod = newsInfo.IsUploadMethod;
                }
                var newsId = _newsRepository.Save(newsData);
                _newsAccessUnitOfWork.NewsAccessCodeRepository.DeleteByNewsId(newsId);
                SaveNewsAccessCodeRoles(newsId, news.SelectedAccessCodes);
                _newsAccessUnitOfWork.NewsSecurityRoleRepository.DeleteByNewsId(newsId);
                SaveNewsSecurityRoles(newsId, news.SelectedRoles);
                _newsAccessUnitOfWork.NewsCustomerSegmentRepository.DeleteByNewsId(newsId);
                SaveNewsCustomerSegments(newsId, news.SelectedCustomerSegments);
                _newsAccessUnitOfWork.NewsLanguageMappingRepository.DeleteByNewsId(newsId);
                SaveNewsLanguages(newsId, news.SelectedLanguageCodes);
                if (news.IsReUploadUsers)
                {
                    _newsAccessUnitOfWork.NewsUserMappingRepository.DeleteByNewsId(newsId);
                }
                SaveNewsUserMappings(newsId, userDetails);
                news.Id = newsId;
                //Send mail notification
                if (!IsNewsExpired(newsAddedDate, newsData.ExpiryDays) && !SendNotificationEmail(news))
                {
                    response.Status = ResponseStatus.NotificationEmailSentError;
                    return response;
                }
                if (!userRoles.Contains(UserRole.CompanyAdministrator) && news.CompanyId == null)
                {
                    LogUsage(news);
                }
                response.Status = ResponseStatus.Success;
                return response;
            }
            response.Status = ResponseStatus.Failure;
            return response;
        }

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sub-site access list by company id.
        /// </returns>
        public ICollection<Model.BusinessModel.SubSite.SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId)
        {
            var subSites = _newsAccessUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId);
            return Mapper.Map<ICollection<CompanySiteAccessDTO>, ICollection<Model.BusinessModel.SubSite.SubSiteInformation>>(subSites);
        }

        /// <summary>
        /// Sends the notification email.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>Return email sent or not status</returns>
        private bool SendNotificationEmail(News news)
        {
            var isSend = true;
            if (news.IsEnable && news.IsSendEmail && !news.IsArchive)
            {
                isSend = _newsNotificationMail.SendNotificationEmail(news);
            }
            return isSend;
        }

        /// <summary>
        /// Logs the usage.
        /// </summary>
        /// <param name="news">The news.</param>
        private void LogUsage(News news)
        {
            var logData = new ApplicationUsageLog
            {
                EventId = news.Id.HasValue ? EventType.ContentEdited : EventType.ContentCreated,
                ChangesMade = news.Id.HasValue ? "News Edited = " + news.Header : "News Created = " + news.Header,
                UserId = news.LoggedInUserId,
                ChangesMadeByUserId = news.LoggedInUserId,
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                Remarks = RemarkMessageForLog(news)
            };
            _logger.LogApplicationUsage(logData);
        }

        /// <summary>
        /// Remarks the message for log.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string RemarkMessageForLog(News news)
        {
            var message = new StringBuilder();
            message.Append("Additional informations: ");
            message.Append("IsSendEmail: " + news.IsSendEmail + ", IsEnable: " + news.IsEnable + ", IsArchive: " + news.IsArchive + ", Category: " + news.Category);
            if (news.SelectedAccessCodes != null && news.SelectedAccessCodes.Count > 0)
            {
                message.Append(", AccessCodes: " + string.Join(", ", news.SelectedAccessCodes));
            }
            if (news.SelectedRoles != null && news.SelectedRoles.Count > 0)
            {
                message.Append(", Roles: " + string.Join(", ", news.SelectedRoles));
            }
            if (news.SubSiteId.HasValue)
            {
                message.Append(", SubSiteId: " + news.SubSiteId.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (news.CompanyType.HasValue)
            {
                message.Append(", CompanyType: " + news.CompanyType.Value.ToString(CultureInfo.InvariantCulture));
            }
            return message.ToString();
        }

        /// <summary>
        /// Determines whether news is expired or not.
        /// </summary>
        /// <param name="dateAdded">The date added.</param>
        /// <param name="expiryDays">The expiry days.</param>
        /// <returns>
        ///  return true if news is expired otherwise false.
        /// </returns>
        public static bool IsNewsExpired(DateTime? dateAdded, int? expiryDays)
        {
            return dateAdded.HasValue && expiryDays.HasValue && (expiryDays.Value.Equals(0) ? (dateAdded.Value.AddDays(1) < DateTime.Now) : (dateAdded.Value.AddDays(expiryDays.Value) < DateTime.Now));
        }

        /// <summary>
        /// Saves the news security roles.
        /// </summary>
        private void SaveNewsSecurityRoles(int newsId, ICollection<string> selectedRoles)
        {
            if (newsId > 0 && selectedRoles != null && selectedRoles.Count > 0)
            {
                foreach (var newsSecurityRole in selectedRoles.Select(role => new NewsSecurityRole { NewsId = newsId, Authority = role }))
                {
                    _newsAccessUnitOfWork.NewsSecurityRoleRepository.Save(newsSecurityRole);
                }
            }
        }

        /// <summary>
        /// Saves the news access code roles.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <param name="selectedAccessCodeIds">The selected access code ids.</param>
        private void SaveNewsAccessCodeRoles(int newsId, ICollection<int> selectedAccessCodeIds)
        {
            if (newsId > 0 && selectedAccessCodeIds != null && selectedAccessCodeIds.Count > 0)
            {
                var newsAccessCodes = selectedAccessCodeIds.Select(accessCodeId => new NewsAccessCode { NewsId = newsId, AccessCodeId = accessCodeId }).ToList();
                _newsAccessUnitOfWork.NewsAccessCodeRepository.Save(newsAccessCodes);
            }
        }

        /// <summary>
        /// Saves the news customer segments.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <param name="selectedCustomerSegmentsIds">The selected customer segments ids.</param>
        private void SaveNewsCustomerSegments(int newsId, ICollection<long> selectedCustomerSegmentsIds)
        {
            if (newsId > 0 && selectedCustomerSegmentsIds != null && selectedCustomerSegmentsIds.Count > 0)
            {
                var newsCustomerSegments = selectedCustomerSegmentsIds.Select(customerSegmentId => new NewsCustomerSegment { NewsId = newsId, CustomerSegmentId = customerSegmentId }).ToList();
                _newsAccessUnitOfWork.NewsCustomerSegmentRepository.Save(newsCustomerSegments);
            }
        }

        /// <summary>
        /// Saves the news languages.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <param name="selectedNewsLanguageIds">The selected news language ids.</param>
        private void SaveNewsLanguages(int newsId, ICollection<long> selectedNewsLanguageIds)
        {
            if (newsId > 0 && selectedNewsLanguageIds != null && selectedNewsLanguageIds.Count > 0)
            {
                var newsLanguages = selectedNewsLanguageIds.Select(languageId => new NewsLanguageMapping { NewsId = newsId, LanguageId = languageId }).ToList();
                _newsAccessUnitOfWork.NewsLanguageMappingRepository.Save(newsLanguages);
            }
        }

        /// <summary>
        /// Saves the news user mappings.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <param name="userDetails">The user details.</param>
        private void SaveNewsUserMappings(int newsId, ICollection<UserDetail> userDetails)
        {
            if (newsId > 0 && userDetails != null && userDetails.Count > 0)
            {
                var newsUserMappings = userDetails.Where(x => x.IsValidUser).Select(x => new NewsUserMapping { NewsId = newsId, UserId = x.UserId }).ToList();
                _newsAccessUnitOfWork.NewsUserMappingRepository.Save(newsUserMappings);
            }
        }

        /// <summary>
        /// Gets the valid and in-Valid users.
        /// </summary>
        /// <param name="users">The users.</param>
        /// <returns>Return valid and invalid users</returns>
        private ICollection<UserDetail> GetValidAndInValidUsers(ICollection<UserDetail> users)
        {
            var userDetails = new List<UserDetail>();
            var batchProcessDetails = GetBatchProcessDetails(users);
            if (users.Count > 0)
            {
                foreach (var item in users)
                {
                    item.IsValidUser = batchProcessDetails.Any(x => x.UserID == item.UserId && string.Equals(x.Email.Trim(), item.Email.Trim(), StringComparison.OrdinalIgnoreCase));
                }
                userDetails.AddRange(users);
            }
            return userDetails;
        }

        /// <summary>
        /// Gets the batch process details.
        /// </summary>
        /// <param name="users">The users.</param>
        /// <returns>Return user details</returns>
        private ICollection<AppUserDTO> GetBatchProcessDetails(ICollection<UserDetail> users)
        {
            var userDetails = new List<AppUserDTO>();
            var userIds = users.Select(x => x.UserId).Distinct().ToList();
            foreach (var userId in BuildBatchWithRange(userIds, BatchSize.News))
            {
                var userInfo = _newsAccessUnitOfWork.AppUserRepository.GetUserDetails(userId.ToList());
                if (userInfo != null && userInfo.Count > 0)
                {
                    userDetails.AddRange(userInfo);
                }
            }
            return userDetails;
        }

        /// <summary>
        /// Builds the batch with range.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fullList">The full list.</param>
        /// <param name="batchSize">Size of the batch.</param>
        /// <returns>Return batch </returns>
        private static IEnumerable<IEnumerable<T>> BuildBatchWithRange<T>(List<T> fullList, int batchSize)
        {
            var chunkedList = new List<List<T>>();
            var index = 0;
            while (index < fullList.Count)
            {
                var rest = fullList.Count - index;
                chunkedList.Add(rest >= batchSize ? fullList.GetRange(index, batchSize) : fullList.GetRange(index, rest));
                index += batchSize;
            }
            return chunkedList;
        }

        #endregion
    }
}