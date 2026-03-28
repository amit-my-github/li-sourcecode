using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Awareness service proxy class
    /// </summary>
    public class AwarenessServiceProxy : ServiceProxyBase, IAwarenessServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AwarenessServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/Awareness/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the awareness to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns add awareness to homepage response
        /// </returns>
        public AddAwarenessToHomepageResponse GetAwarenessToAddOnHomepage(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AddAwarenessToHomepageResponse>("GetAwarenessToAddOnHomepage", queryParam);
        }

        /// <summary>
        /// Adds the awareness on personal homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest request)
        {
            return MakeRequest<string, AddAwarenessOnHomepageRequest>("AddAwarenessOnPersonalHomepage", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the awareness for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns awareness for homepage
        /// </returns>
        public ICollection<HomepageAwarenessItem> GetAwarenessForHomepage(int userId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<HomepageAwarenessItem>>("GetAwarenessForHomepage", queryParam);
        }

        /// <summary>
        /// Changes the awareness status on personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string ChangeAwarenessStatusOnPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest requestData)
        {
            return MakeRequest<string, PinnedUnpinnedAwarenessFromHomepageRequest>("ChangeAwarenessStatusOnPersonalHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the awareness execution details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns awareness execution details.
        /// </returns>
        public AwarenessExecutionDetails GetAwarenessExecutionDetails(int awarenessId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"awarenessId", awarenessId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AwarenessExecutionDetails>("GetAwarenessExecutionDetails", queryParam);
        }

        /// <summary>
        /// Gets the information of newly added documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns awareness new documents response
        /// </returns>
        public AwarenessNewDocumentsResponse GetInformationOfNewlyAddedDocuments(AwarenessNewDocumentsRequest request)
        {
            return MakeRequest<AwarenessNewDocumentsResponse, AwarenessNewDocumentsRequest>("GetInformationOfNewlyAddedDocuments", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the homepage awareness preview.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns awareness preview for homepage
        /// </returns>
        public HomepageAwarenessPreview GetPreview(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<HomepageAwarenessPreview>("GetPreview", queryParam);
        }

        /// <summary>
        /// Determines whether awareness is added on homepage for the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return response of added awareness on homepage
        /// </returns>
        public AddAwarenessOnHomepageResponse CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequest requestData)
        {
            return MakeRequest<AddAwarenessOnHomepageResponse, AddAwarenessOnHomepageRequest>("CheckAwarenessAddedOnHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Removes the awareness from homepage.
        /// </summary>
        /// <param name="removeAwarenessFromHomepageRequest">The remove awareness from homepage request.</param>
        /// <returns>Returns status for removing the awareness.</returns>
        public string RemoveAwarenessFromHomepage(RemoveAwarenessFromHomepageRequest removeAwarenessFromHomepageRequest)
        {
            return MakeRequest<string, RemoveAwarenessFromHomepageRequest>("RemoveAwarenessFromHomepage", ServiceRequestType.Post, removeAwarenessFromHomepageRequest);
        }

        #endregion
    }
}