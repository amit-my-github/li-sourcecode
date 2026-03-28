using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company list parser.
    /// </summary>
    public interface ICompanyListParser : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="companyListData">The company list data.</param>
        /// <returns>
        /// Returns list of company data
        /// </returns>
        ICollection<CompanyData> Parse(DataTable companyListData);

        #endregion
    }
}