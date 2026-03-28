using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the publisher sso provider.
    /// </summary>
    public interface IPublisherSsoProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publishersso details
        /// </returns>
        ICollection<PublisherSsoResponse> GetSso(int companyId);


        /// <summary>
        /// Gets the IsSessionVariableExits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="requestVariable">The requestVariable identifier.</param>
        /// <returns>
        /// Returns publishersso details
        /// </returns>
        bool IsSessionVariableExits(int companyId, string requestVariable);
    }
}
