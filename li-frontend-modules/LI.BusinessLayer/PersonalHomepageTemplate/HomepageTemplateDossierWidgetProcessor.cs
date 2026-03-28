using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier widget processor class
    /// </summary>
    public class HomepageTemplateDossierWidgetProcessor : BusinessBase, IHomepageTemplateDossierWidgetProcessor
    {
        #region Member variables

        /// <summary>
        /// Dossier home page repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// Shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// Dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateDossierWidgetProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageDossierRepository">The dossier widget repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        public HomepageTemplateDossierWidgetProcessor(string subSiteCode, IHomepageDossierRepository homepageDossierRepository, ISharedDossierRepository sharedDossierRepository, IDossierRepository dossierRepository)
        {
            _homepageDossierRepository = homepageDossierRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _dossierRepository = dossierRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Apply the changes for dossier widget.
        /// </summary>
        /// <param name="dsDossierItems">The ds dossier items.</param>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        public void ApplyChangesForDossierWidget(DataSet dsDossierItems, List<int> userIdList, int sharingType)
        {
            const int privateSharingType = SharingTypes.Private;
            if (dsDossierItems == null)
            {
                return;
            }
            foreach (DataRow drDossier in dsDossierItems.Tables[0].Rows)
            {
                var dossierId = Convert.ToInt64(drDossier["DossierId"], CultureInfo.InvariantCulture);
                long? subDossierDocId = null;
                if (drDossier["SubDossierDocId"] != DBNull.Value)
                {
                    subDossierDocId = Convert.ToInt64(drDossier["SubDossierDocId"], CultureInfo.InvariantCulture);
                }
                var newlyAddedUserIdList = _homepageDossierRepository.AddDossierOnHomepageFromTemplate(userIdList, dossierId, subDossierDocId, ConfigurationParameter.MaxPinnedDossiersOnHomepage);
                _sharedDossierRepository.AddSharedDossierItem(newlyAddedUserIdList, dossierId, DossierSharingAddedFromType.Individual, SharingAccessType.Read);
                _dossierRepository.UpdateDossierSharingType(dossierId, sharingType, privateSharingType);
            }
        }

        #endregion
    }
}
