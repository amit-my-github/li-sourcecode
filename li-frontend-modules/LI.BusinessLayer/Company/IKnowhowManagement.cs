using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the knowhow management.
    /// </summary>
    public interface IKnowhowManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the knowhow by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteKnowhowByCompanyId(int companyId);

        /// <summary>
        /// Gets the knowhow details by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow response
        /// </returns>
        KnowhowResponse GetKnowhowDetailsByCompanyId(int companyId);

        /// <summary>
        /// Saves the specified knowhow data.
        /// </summary>
        /// <param name="knowhowData">The knowhow data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string Save(KnowhowRequest knowhowData);

        #endregion
    }
}