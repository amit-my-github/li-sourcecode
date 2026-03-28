using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepage;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Custom link manager class
    /// </summary>
    public class CustomLinkManager : BusinessBase, ICustomLinkManager
    {
        #region Member variables

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The custom link repository
        /// </summary>
        private readonly IHomepageCustomLinkRepository _customLinkRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomLinkManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="log">The log.</param>
        /// <param name="customLinkRepository">The custom link repository.</param>
        public CustomLinkManager(string subSiteCode, ISubSiteInformation subSiteInformation, ILogger log, IHomepageCustomLinkRepository customLinkRepository)
        {
            _subSiteInformation = subSiteInformation;
            _log = log;
            _customLinkRepository = customLinkRepository;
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
        /// Gets the custom link detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns custom link detail with respect to given user identifier and custom link identifier</returns>
        public CustomLinkResponse GetCustomLinkDetail(int userId, long customLinkId)
        {
            if (userId > 0 && customLinkId > 0)
            {
                var response = _customLinkRepository.GetCustomLinkDetail(userId, customLinkId);
                return Mapper.Map<HomepageCustomLinkDTO, CustomLinkResponse>(response);
            }
            return null;
        }

        /// <summary>
        /// Gets the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns all custom links saved by user with user identifier</returns>
        public ICollection<CustomLinkResponse> GetCustomLinksByUserId(int userId)
        {
            if (userId > 0)
            {
                var response = _customLinkRepository.GetCustomLinksByUserId(userId);
                return Mapper.Map<ICollection<HomepageCustomLinkDTO>, ICollection<CustomLinkResponse>>(response);
            }
            return Enumerable.Empty<CustomLinkResponse>().ToList();
        }

        /// <summary>
        /// Deletes the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns response after deleting the custom link</returns>
        public string Delete(CustomLinkRequest customLinkRequest)
        {
            if (customLinkRequest != null && customLinkRequest.Id > 0 && customLinkRequest.UserId > 0)
            {
                var response = _customLinkRepository.DeleteByCustomLinkId(customLinkRequest.UserId, customLinkRequest.Id);
                if (response)
                {
                    UsageLogForDelete(customLinkRequest);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.NotFound;
            }
            return null;
        }

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns response after saving/update the custom link</returns>
        public string Save(CustomLinkRequest customLinkRequest)
        {
            if (customLinkRequest != null)
            {
                if (_customLinkRepository.GetCountByUserId(customLinkRequest.UserId) < ConfigurationParameter.MaximumCustomLinksOnHomepage)
                {
                    var customLinks = Mapper.Map<CustomLinkRequest, HomepageCustomLink>(customLinkRequest);
                    _customLinkRepository.Save(customLinks);
                    UsageLogForSave(customLinkRequest, customLinkRequest.Id == 0 ? EventType.PhpAddNewItem : EventType.PhpEditItem);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.CustomLinkMaximumLimitReached;
            }
            return null;
        }

        /// <summary>
        /// Save the application usage log after saving custom link.
        /// </summary>
        /// <param name="requestData">requested data for save</param>
        /// <param name="eventType">Type of the event.</param>
        private void UsageLogForSave(CustomLinkRequest requestData, int eventType)
        {
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = eventType,
                UserId = requestData.UserId,
                CompanyId = requestData.CompanyId,
                ChangesMade = CustomLinkChangesMades(requestData.Url),
                Timestamp = DateTime.Now,
                Department = requestData.Department,
                FunctionArea = requestData.FunctionArea,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Save the application usage log after deleting custom link.
        /// </summary>
        /// <param name="requestData">requested data for delete</param>
        private void UsageLogForDelete(CustomLinkRequest requestData)
        {
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = EventType.PhpRemoveItem,
                UserId = requestData.UserId,
                CompanyId = requestData.CompanyId,
                ChangesMade = CustomLinkChangesMades(requestData.Url),
                Timestamp = DateTime.Now,
                Department = requestData.Department,
                FunctionArea = requestData.FunctionArea,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Customs the link changes mades.
        /// </summary>
        /// <param name="customLinkUrl">The custom link URL.</param>
        /// <returns>Returns the string to be logged.</returns>
        private static string CustomLinkChangesMades(string customLinkUrl)
        {
            return string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.CustomLink, customLinkUrl);
        }

        #endregion 
    }
}