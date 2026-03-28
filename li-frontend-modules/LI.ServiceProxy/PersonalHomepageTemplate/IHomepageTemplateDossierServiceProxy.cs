using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template dossier service proxy.
    /// </summary>
    public interface IHomepageTemplateDossierServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add dossier action status
        /// </returns>
        string AddHomepageTemplateDossier(AddHomepageTemplateDossierRequest requestData);


        /// <summary>
        /// Deletes the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add dossier action status
        /// </returns>
        string DeleteHomepageTemplateDossier(DeleteHomepageTemplateDossierRequest requestData);

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return Homepage template dossier list response model list
        /// </returns>
        ICollection<HomepageTemplateDossierListResponse> GetHomepageTemplateDossierList(HomepageTemplateDossierListRequest request);

        /// <summary>
        /// Gets the add to homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return add dossier to homepage template response class
        /// </returns>
        AddDossierToHomepageResponse GetAddToHomepageTemplateDossierList(AddToHomepageTemplateDossierRequest request);

        #endregion
    }
}
