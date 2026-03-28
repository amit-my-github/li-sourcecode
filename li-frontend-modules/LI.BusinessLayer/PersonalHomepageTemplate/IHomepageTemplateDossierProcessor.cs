using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template dossier processor
    /// </summary>
    public interface IHomepageTemplateDossierProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Apply the changes for dossier.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        void ApplyChangesForDossier(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId);

        #endregion
    }
}
