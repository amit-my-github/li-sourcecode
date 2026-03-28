using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier tag management class.
    /// </summary>
    public class DossierTagManagement : BusinessBase, IDossierTagManagement
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier tag repository
        /// </summary>
        private readonly IDossierTagRepository _dossierTagRepository;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier tag mapping repository
        /// </summary>
        private readonly IDossierTagMappingRepository _dossierTagMappingRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The dossier widget manager
        /// </summary>
        private readonly IDossierWidgetManager _dossierWidgetManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierTagManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierTagRepository">The dossier tag repository.</param>
        /// <param name="dossierTagMappingRepository">The dossier tag mapping repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="dossierWidgetManager">The dossier widget manager.</param>
        public DossierTagManagement(string subSiteCode, IDossierAuthorization dossierAuthorization, IDossierRepository dossierRepository, IDossierTagRepository dossierTagRepository, IDossierTagMappingRepository dossierTagMappingRepository, IUserPreferencesRepository userPreferencesRepository, IDossierWidgetManager dossierWidgetManager)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierRepository = dossierRepository;
            _dossierTagRepository = dossierTagRepository;
            _dossierTagMappingRepository = dossierTagMappingRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _dossierWidgetManager = dossierWidgetManager;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _dossierWidgetManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _dossierWidgetManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns tags.
        /// </returns>
        public DossierTagResponse GetTags(long dossierId, int userId)
        {
            var dossierTagResponse = new DossierTagResponse();
            var dossierName = _dossierRepository.GetDossierName(dossierId);
            if (!string.IsNullOrWhiteSpace(dossierName))
            {
                dossierTagResponse.Name = dossierName;
            }
            var tags = _dossierTagRepository.GetTagsByUserId(userId, dossierId);
            var existingTags = _dossierTagRepository.GetTagsIdByDossierId(dossierId);
            if (tags != null && tags.Count > 0)
            {
                foreach (var tag in tags)
                {
                    var dossierTags = new DossierTags
                    {
                        Id = tag.ID,
                        Name = tag.TagName
                    };
                    if (existingTags.HasItem() && existingTags.Contains(tag.ID))
                    {
                        dossierTags.IsSelected = true;
                    }
                    dossierTagResponse.Tags.Add(dossierTags);
                }
            }
            return dossierTagResponse;
        }

        /// <summary>
        /// Saves the specified dossier tag request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string Save(DossierTagRequest request)
        {
            if (request != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                MapTags(request.Tags, request.UserId, request.DossierId, request.SelectedTags);
                return ResponseStatus.Success;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Maps the tags.
        /// </summary>
        /// <param name="dossierTags">The dossier tags.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="selectedTags">The selected tags.</param>
        private void MapTags(ICollection<string> dossierTags, int userId, long dossierId, ICollection<int> selectedTags)
        {
            if (selectedTags != null && selectedTags.Count > 0)
            {
                var existingTagsId = _dossierTagRepository.GetTagsIdByDossierId(dossierId);
                var assignTagsId = selectedTags.Where(x => !existingTagsId.Contains(x)).ToList();
                var removeTagsId = existingTagsId.Where(x => !selectedTags.Contains(x)).ToList();
                if (assignTagsId.Count > 0)
                {
                    _dossierTagMappingRepository.CreateMapping(assignTagsId, userId, dossierId);
                }
                if (removeTagsId.Count > 0)
                {
                    _dossierTagMappingRepository.RemoveMapping(removeTagsId, dossierId);
                }
            }
            else
            {
                _dossierTagMappingRepository.RemoveDossierTagsMapping(dossierId);
            }
            if (dossierTags != null && dossierTags.Count > 0)
            {
                var tags = _dossierTagRepository.GetTags(dossierTags);
                if (tags != null && tags.Count > 0)
                {
                    var tagIds = tags.Select(x => x.ID).ToList();
                    var tagNames = tags.Select(x => x.TagName).ToList();
                    var newTags = dossierTags.Where(x => !tagNames.Contains(x)).Select(x => x).ToList();
                    _dossierTagMappingRepository.CreateMapping(tagIds, userId, dossierId);
                    if (newTags.Count > 0)
                    {
                        _dossierTagMappingRepository.Save(newTags, userId, dossierId);
                    }
                }
                else
                {
                    _dossierTagMappingRepository.Save(dossierTags, userId, dossierId);
                }
            }
            AddUnPinnedDossierOnHomepage(userId, dossierId);
        }

        /// <summary>
        /// Adds the un pinned dossier on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        private void AddUnPinnedDossierOnHomepage(int userId, long dossierId)
        {
            if (_userPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var homepageDossier = new HomepageDossier { UserId = userId, DossierId = dossierId, IsPinned = false, ModifiedDate = DateTime.Now };
                _dossierWidgetManager.AddUnpinnedDossier(homepageDossier);
            }
        }

        #endregion
    }
}
