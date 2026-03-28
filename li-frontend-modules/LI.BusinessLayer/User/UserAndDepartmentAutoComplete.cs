using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User and department autocomplate class
    /// </summary>
    public class UserAndDepartmentAutoComplete : BusinessBase, IUserAndDepartmentAutoComplete
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;
        
        #endregion

        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="UserAndDepartmentAutoComplete"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public UserAndDepartmentAutoComplete(string subSiteCode, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user and department automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Return list of user and department name by search text
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.User.SharingAutoCompleteData.set_Text(System.String)")]
        public ICollection<SharingAutoCompleteData> GetUserAndDepartmentAutoCompleteList(string searchText, int userId, string dossierType)
        {
            ICollection<SharingAutoCompleteData> responseItems = null;
            if (string.Equals(searchText, DepartmentType.SearchText, StringComparison.OrdinalIgnoreCase))
            {
                responseItems = new List<SharingAutoCompleteData> { new SharingAutoCompleteData { ItemType = SharingTypeFilter.Department, Value = DepartmentType.SearchText, Text = DepartmentType.NoDepartmentv2.Trim(), DisplayText = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode) } };
                return responseItems;
            }

            var maxCountForUser = ConfigurationParameter.AutoCompleteSuggestionMaxCount;
            _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var autoCompleteData = _appUserRepository.GetUserAndDepartmentAutoComplete(searchText, userId, maxCountForUser, dossierType);
            if (autoCompleteData != null && autoCompleteData.Tables[0] != null)
            {
                responseItems = autoCompleteData.Tables[0].AsEnumerable().Select(itm => new SharingAutoCompleteData
                        {
                            ItemType = itm["Type"].ToString(),
                            Text = itm["Text"].ToString(),
                            Value = itm["Value"].ToString(),
                            UserStatus = itm["Status"].ToString(),
                            Email= itm["Email"].ToString(),
                            DisplayText = itm["Value"].ToString()
                }).ToList();
            }
            return responseItems;
        }

        #endregion
    }
}
