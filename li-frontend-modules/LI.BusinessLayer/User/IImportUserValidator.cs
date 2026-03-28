using LI.Model.BusinessModel.User;
using System.Data;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for import user validator.
    /// </summary>
    public interface IImportUserValidator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether is user data valid the specified import user detail.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <returns>Returns true if invalidate data else false.</returns>
        bool IsUserDataValid(ImportUserDetails importUserDetail);

        /// <summary>
        /// Determines whether is user date valid the specified import user detail.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <param name="companyDetailsForImport">The company details for import.</param>
        /// <returns>Returns true if invalidate data else false.</returns>
        bool IsUserDateValid(ImportUserDetails importUserDetail, DataSet companyDetailsForImport);

        #endregion
    }
}
