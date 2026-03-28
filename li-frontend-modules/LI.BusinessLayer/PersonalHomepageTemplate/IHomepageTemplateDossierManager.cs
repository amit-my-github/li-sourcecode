using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template dossier manager.
    /// </summary>
    public interface IHomepageTemplateDossierManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add to homepage template dossier status
        /// </returns>
        string AddHomepageTemplateDossier(AddHomepageTemplateDossierRequest requestData);

        /// <summary>
        /// Deletes the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        string DeleteHomepageTemplateDossier(DeleteHomepageTemplateDossierRequest requestData);

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template dossier list response model list
        /// </returns>
        ICollection<HomepageTemplateDossierListResponse> GetHomepageTemplateDossierList(int homepageTemplateId, int companyId);

        /// <summary>
        /// Gets the add to homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return add dossier to homepage response class
        /// </returns>
        AddDossierToHomepageResponse GetAddToHomepageTemplateDossierList(AddToHomepageTemplateDossierRequest request);

        #endregion
    }
}
