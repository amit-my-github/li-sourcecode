using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company sso provider.
    /// </summary>
    public interface ICompanySsoProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the company sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company sso
        /// </returns>
        CompanySso GetCompanySso(int companyId);
    }
}
