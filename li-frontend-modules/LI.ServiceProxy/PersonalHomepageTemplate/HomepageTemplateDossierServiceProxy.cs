using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier service proxy class
    /// </summary>
    public class HomepageTemplateDossierServiceProxy : ServiceProxyBase, IHomepageTemplateDossierServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateDossierServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageTemplateDossierServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepageTemplate/HomepageTemplateDossier/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods


        /// <summary>
        /// Adds the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add dossier action status
        /// </returns>
        public string AddHomepageTemplateDossier(AddHomepageTemplateDossierRequest requestData)
        {
            return MakeRequest<string, AddHomepageTemplateDossierRequest>("AddHomepageTemplateDossier", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Deletes the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add dossier action status
        /// </returns>
        public string DeleteHomepageTemplateDossier(DeleteHomepageTemplateDossierRequest requestData)
        {
           return MakeRequest<string, DeleteHomepageTemplateDossierRequest>("DeleteHomepageTemplateDossier", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Homepage template dossier list
        /// </returns>
        public ICollection<HomepageTemplateDossierListResponse> GetHomepageTemplateDossierList(HomepageTemplateDossierListRequest request)
        {
            return MakeRequest<ICollection<HomepageTemplateDossierListResponse>, HomepageTemplateDossierListRequest>("GetHomepageTemplateDossierList", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the add to homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns dossier list to add on homepage template
        /// </returns>
        public AddDossierToHomepageResponse GetAddToHomepageTemplateDossierList(AddToHomepageTemplateDossierRequest request)
        {
            return MakeRequest<AddDossierToHomepageResponse, AddToHomepageTemplateDossierRequest>("GetAddToHomepageTemplateDossierList", ServiceRequestType.Post, request);
        }

        #endregion
    }
}

