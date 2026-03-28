using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    ///  Interface for awareness service proxy
    /// </summary>
    public interface IAwarenessServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the awareness to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns add awareness to homepage response
        /// </returns>
        AddAwarenessToHomepageResponse GetAwarenessToAddOnHomepage(int userId);

        /// <summary>
        /// Adds the awareness on personal homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest request);

        /// <summary>
        /// Gets the awareness for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns awareness for homepage
        /// </returns>
        ICollection<HomepageAwarenessItem> GetAwarenessForHomepage(int userId, int companyId);

        /// <summary>
        /// Changes the awareness status on personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ChangeAwarenessStatusOnPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest requestData);

        /// <summary>
        /// Gets the awareness execution details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns awareness execution details.
        /// </returns>
        AwarenessExecutionDetails GetAwarenessExecutionDetails(int awarenessId, int userId);

        /// <summary>
        /// Gets the information of newly added documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns awareness new documents response
        /// </returns>
        AwarenessNewDocumentsResponse GetInformationOfNewlyAddedDocuments(AwarenessNewDocumentsRequest request);

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns homepage awareness preview 
        /// </returns>
        HomepageAwarenessPreview GetPreview(int alertId, int userId);

        /// <summary>
        /// Determines whether awareness is added on homepage for the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return response of added awareness on homepage
        /// </returns>
        AddAwarenessOnHomepageResponse CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequest requestData);

        /// <summary>
        /// Removes the awareness from homepage.
        /// </summary>
        /// <param name="removeAwarenessFromHomepageRequest">The remove awareness from homepage request.</param>
        /// <returns>Returns status for removing the awareness.</returns>
        string RemoveAwarenessFromHomepage(RemoveAwarenessFromHomepageRequest removeAwarenessFromHomepageRequest);

        #endregion
    }
}