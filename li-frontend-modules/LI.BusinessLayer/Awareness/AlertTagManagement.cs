using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert tag management class.
    /// </summary>
    public class AlertTagManagement : BusinessBase, IAlertTagManagement
    {
        #region Member variables

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The alert tag repository
        /// </summary>
        private readonly IAlertTagRepository _alertTagRepository;

        /// <summary>
        /// The alert tag mapping repository
        /// </summary>
        private readonly IAlertTagMappingRepository _alertTagMappingRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertTagManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="alertTagRepository">The alert tag repository.</param>
        /// <param name="alertTagMappingRepository">The alert tag mapping repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="alertRepository">The alert repository.</param>
        public AlertTagManagement(string subSiteCode, IAlertAuthorization alertAuthorization, IAlertTagRepository alertTagRepository, IAlertTagMappingRepository alertTagMappingRepository, IUserPreferencesRepository userPreferencesRepository, IAwarenessWidgetManager awarenessWidgetManager, IAlertRepository alertRepository)
        {
            _alertAuthorization = alertAuthorization;
            _alertTagRepository = alertTagRepository;
            _alertTagMappingRepository = alertTagMappingRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _awarenessWidgetManager = awarenessWidgetManager;
            _alertRepository = alertRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the tag.
        /// </summary>
        /// <param name="alertTagRequest">The alert tag request.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string Save(AlertTagRequest alertTagRequest)
        {
            if (alertTagRequest != null)
            {
                if (!_alertAuthorization.AuthorizeAlertAccess(alertTagRequest.UserId, new List<int> { alertTagRequest.AlertId }, AlertAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                MapTags(alertTagRequest.Tags, alertTagRequest.UserId, alertTagRequest.AlertId, alertTagRequest.SelectedTags);
                AddUnPinnedAwarenessOnHomepage(alertTagRequest.UserId, alertTagRequest.AlertId, AwarenessFixFilterType.Alert);
                return ResponseStatus.Success;
            }
            return ResponseStatus.NoAccess;
        }

        /// <summary>
        /// Gets the alert tags.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert tags.
        /// </returns>
        public AlertTagResponse GetAlertTags(int alertId, int userId)
        {
            var alertTagResponse = new AlertTagResponse {Status = ResponseStatus.Success};
            if (!_alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.WriteAccess))
            {
                alertTagResponse.Status = ResponseStatus.NoAccess;
                return alertTagResponse;
            }
            alertTagResponse.Name = _alertRepository.GetAlertName(alertId);
            var allTags = _alertTagRepository.GetTagsByUserId(userId);
            var existingTags = _alertTagRepository.GetTagsIdByAlertId(alertId);
            if (allTags != null && allTags.Count > 0)
            {
                foreach (var tag in allTags)
                {
                    var tempTag = new AlertTags
                    {
                        Id = tag.ID,
                        Name = tag.TagName
                    };
                    if (existingTags.HasItem() && existingTags.Contains(tag.ID))
                    {
                        tempTag.IsSelected = true;
                    }
                    alertTagResponse.Tags.Add(tempTag);
                }                
            }
            return alertTagResponse;
        }

        /// <summary>
        /// Maps the tags.
        /// </summary>
        /// <param name="alertTags">The alert tags.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="selectedTags">The selected tags.</param>
        private void MapTags(ICollection<string> alertTags, int userId, int alertId, ICollection<int> selectedTags)
        {
            if (selectedTags != null && selectedTags.Count > 0)
            {
                var existTagsId = _alertTagRepository.GetTagsIdByAlertId(alertId);
                var assignTagsId = selectedTags.Where(x => !existTagsId.Contains(x)).ToList();
                var removeTagsId = existTagsId.Where(x => !selectedTags.Contains(x)).ToList();
                if (assignTagsId.Count > 0)
                {
                    _alertTagMappingRepository.CreateMapping(assignTagsId, userId, alertId);
                }
                if (removeTagsId.Count > 0)
                {
                    _alertTagMappingRepository.RemoveMapping(removeTagsId, alertId);
                }
            }
            else
            {
                _alertTagMappingRepository.RemoveAllAlertTagsMapping(alertId);
            }
            if (alertTags != null && alertTags.Count > 0)
            {
                var tags = _alertTagRepository.GetTags(alertTags);
                if (tags != null && tags.Count > 0)
                {
                    var tagsId = tags.Select(x => x.ID).ToList();
                    var tagsName = tags.Select(x => x.TagName).ToList();
                    var newTags = alertTags.Where(x => !tagsName.Contains(x)).Select(x => x).ToList();
                    _alertTagMappingRepository.CreateMapping(tagsId, userId, alertId);
                    if (newTags.Count > 0)
                    {
                        _alertTagMappingRepository.Save(newTags, userId, alertId);
                    }
                }
                else
                {
                    _alertTagMappingRepository.Save(alertTags, userId, alertId);
                }
            }
        }

        /// <summary>
        /// Adds the un pinned awareness on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        private void AddUnPinnedAwarenessOnHomepage(int userId, int alertId, string awarenessType)
        {
            if (_userPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var homepageAwareness = new HomepageAwareness
                {
                    UserId = userId,
                    AwarenessId = alertId,
                    AwarenessType = awarenessType,
                    IsPinned = false,
                    ModifiedDate = DateTime.Now
                };
                _awarenessWidgetManager.AddUnpinnedAwareness(homepageAwareness, false);
            }
        }

        #endregion
    }
}
