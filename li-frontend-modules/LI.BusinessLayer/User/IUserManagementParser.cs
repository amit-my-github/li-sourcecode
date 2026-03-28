using LI.Model.BusinessModel.User;
using System.Data;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User details parser interface.
    /// </summary>
    public interface IUserManagementParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the user detail.
        /// </summary>
        /// <param name="userDetailData">The user detail data.</param>
        /// <returns>
        /// Returns user detail data.
        /// </returns>
        UserDetails ParseUserDetail(DataTable userDetailData);
        
        #endregion
    }
}
