using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier processor class
    /// </summary>
    public class HomepageTemplateDossierProcessor : BusinessBase, IHomepageTemplateDossierProcessor
    {
        #region Member variables

        /// <summary>
        /// Homepage template dossier repository interface
        /// </summary>
        private readonly IHomepageTemplateDossierRepository _homepageTemplateDossierRepository;

        /// <summary>
        /// Homepage template dossier widget processor interface
        /// </summary>
        private readonly IHomepageTemplateDossierWidgetProcessor _homepageTemplateDossierWidgetProcessor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateDossierProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateDossierRepository">The homepage template dossier repository.</param>
        /// <param name="homepageTemplateDossierWidgetProcessor">The homepage template dossier widget processor.</param>
        public HomepageTemplateDossierProcessor(string subSiteCode, IHomepageTemplateDossierRepository homepageTemplateDossierRepository, IHomepageTemplateDossierWidgetProcessor homepageTemplateDossierWidgetProcessor)
        {
            _homepageTemplateDossierRepository = homepageTemplateDossierRepository;
            _homepageTemplateDossierWidgetProcessor = homepageTemplateDossierWidgetProcessor;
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
            _homepageTemplateDossierWidgetProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _homepageTemplateDossierWidgetProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Apply the changes for dossier.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        public void ApplyChangesForDossier(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId)
        {
            _homepageTemplateDossierRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsDossierItems = _homepageTemplateDossierRepository.GetHomepageTemplateDossierList(homepageTemplateId, companyId);
            if (dsDossierItems.HasData())
            {
                _homepageTemplateDossierWidgetProcessor.ApplyChangesForDossierWidget(dsDossierItems, userIdList, sharingType);
            }
        }

        #endregion
    }
}
