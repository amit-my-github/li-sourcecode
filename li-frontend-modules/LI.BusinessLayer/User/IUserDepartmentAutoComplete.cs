using System.Collections.Generic;
using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for department name autocomplete.
    /// </summary>
    public interface IUserDepartmentAutoComplete : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the department data.
        /// </summary>
        /// <param name="companyId">The comapny identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <value>
        /// The department data.
        /// </value>
        ICollection<string> GetDepartment(int companyId, string prefix);

        /// <summary>
        /// Validate the bulk users email list and return valid and invalid emails.
        /// </summary>
        /// <param name="userId">The userId identifier.</param>
        /// <param name="emails">The prefix.</param>
        /// <returns></returns>
        /// <value>
        /// Validate bulk user data.
        /// </value>
        ValidateUserEmailsResponse GetValidateBulkUserList(int userId, ICollection<string> emails);

        #endregion
    }
}
