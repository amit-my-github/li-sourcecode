using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the sso saml management.
    /// </summary>
    public interface ISsoSamlManagement : IBusinessBase
    {
        /// <summary>
        /// Saves company sso saml details.
        /// </summary>
        /// <param name="companySsoSamlDetails">The company sso saml details</param>
        /// <returns>
        /// Returns status as success if data successfully inserted in db otherwise invalid.
        /// </returns>
        string Save(SaveSsoSamlRequest companySsoSamlDetails);

        /// <summary>
        /// Determines whether saml parameter is valid or not.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns>
        /// Returns wether the saml parameter is valid or not.
        /// </returns>
        bool IsValidSamlParameter(string tableName, string propertyName);
    }
}
