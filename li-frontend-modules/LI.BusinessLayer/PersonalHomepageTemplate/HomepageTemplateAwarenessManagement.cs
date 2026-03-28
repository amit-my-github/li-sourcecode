using LI.Core.Common.Constants;
using LI.Data.Repository.Awareness;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness management class
    /// </summary>
    public class HomepageTemplateAwarenessManagement : BusinessBase, IHomepageTemplateAwarenessManagement
    {

        #region Member variables

        /// <summary>
        /// Homepage template alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// Shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// Preselection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateAwarenessManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        public HomepageTemplateAwarenessManagement(string subSiteCode, IAlertRepository alertRepository, ISharedAlertRepository sharedAlertRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository)
        {
            _alertRepository = alertRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Apply the changes for awareness.
        /// </summary>
        /// <param name="awarenessItem">The awareness item.</param>
        /// <param name="newlyAddedUserIdList">The newly added user identifier list.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        public void ApplyChangesForAwareness(HomepageTemplateAwarenessDTO awarenessItem, ICollection<int> newlyAddedUserIdList, int sharingType)
        {
            const string awarenessTypeCustomFilter = AwarenessFixFilterType.CustomFilter;
            const int privateSharingType = SharingTypes.Private;
            if (awarenessItem != null && !string.Equals(awarenessItem.AwarenessType, awarenessTypeCustomFilter, StringComparison.Ordinal))
            {
                _sharedAlertRepository.AddAwarenessOnSharedAlert(newlyAddedUserIdList, awarenessItem.AwarenessId, DossierSharingAddedFromType.Individual, SharingAccessType.Read);
                _alertRepository.UpdateAwarenessSharingType(awarenessItem.AwarenessId, sharingType, privateSharingType);
            }
            else if (awarenessItem != null && string.Equals(awarenessItem.AwarenessType, awarenessTypeCustomFilter, StringComparison.Ordinal))
            {
                _sharedAlertRepository.AddCustomFilterOnSharePreSelectionProfiles(newlyAddedUserIdList, awarenessItem.AwarenessId);
                _preSelectionProfilesRepository.UpdateCustomFilterSharingType(awarenessItem.AwarenessId, sharingType, privateSharingType);
            }
        }

        #endregion
    }
}
