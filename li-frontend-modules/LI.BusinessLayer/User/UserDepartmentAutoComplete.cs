using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User department autocomplete class
    /// </summary>
    public class UserDepartmentAutoComplete : BusinessBase, IUserDepartmentAutoComplete
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

         /// <summary>
         /// The user management unit of work
         /// </summary>
        private readonly IUserManagementUnitOfWork _userManagementUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDepartmentAutoComplete"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userManagementUnitOfWork">The user management unit of work.</param>
        public UserDepartmentAutoComplete(string subSiteCode, IAppUserRepository appUserRepository, IUserManagementUnitOfWork userManagementUnitOfWork)
        {
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
            _userManagementUnitOfWork = userManagementUnitOfWork;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the department data.
        /// </summary>
        /// <param name="companyId">The companyId identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>Return department list</returns>
        public ICollection<string> GetDepartment(int companyId, string prefix)
        {
            return _appUserRepository.GetDepartments(companyId, prefix);
        }

        /// <summary>
        /// Validate the bulk users email list and return valid and invalid emails.
        /// </summary>
        /// <param name="userId">The userId identifier.</param>
        /// <param name="emails">The prefix.</param>
        /// <returns>Return validate bulk user data.</returns>
        public ValidateUserEmailsResponse GetValidateBulkUserList(int userId, ICollection<string> emails)
        {
            var responseItems = new ValidateUserEmailsResponse() ;
            _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var autoCompleteData = _appUserRepository.GetValidateBulkUserList(userId, emails);
            if (autoCompleteData != null)
            {
                responseItems.ValidBulkEmailResponse.AddRange(autoCompleteData.Select(itm => new ValidateUsersFromEmailData
                {
                  FullName =  itm.FullName,
                  UserId =  itm.UserID,
                  Email = itm.Email
                }).ToList());
                responseItems.ValidEmails.AddRange(autoCompleteData.Select(p => p.Email).ToList());
                responseItems.InvalidEmails.AddRange(emails.Except(responseItems.ValidEmails).ToList());
            }
            return responseItems;
        }

        #endregion
    }
}