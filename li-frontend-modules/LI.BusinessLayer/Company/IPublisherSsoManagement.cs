using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the publisher sso management.
    /// </summary>
    public interface IPublisherSsoManagement : IBusinessBase
    {
        /// <summary>
        /// Save publisher sso details.
        /// </summary>
        /// <param name="savePublisherSsoRequest">The save publisher sso request.</param>
        /// <returns>
        /// Returns status as success if data successfully inserted in db otherwise invalid.
        /// </returns>
        string Save(SavePublisherSsoRequest savePublisherSsoRequest);
    }
}
