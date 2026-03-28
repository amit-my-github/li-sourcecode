using LI.Model.BusinessModel.Publisher;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher sso management.
    /// </summary>
    public interface IPublisherSsoManagement : IBusinessBase
    {
        /// <summary>
        /// Deletes the specified sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns status as success if sso deleted otherwise not found.
        /// </returns>
        string Delete(long ssoId);

        /// <summary>
        /// Gets the publisher sso.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Publisher sso
        /// </returns>
        PublisherSso GetPublisherSso(long id);

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// return response as success if data save in db.
        /// </returns>
        SavePublisherSsoResponse Save(PublisherSso requestData);
    }
}
