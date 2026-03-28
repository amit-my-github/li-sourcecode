using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the user name and department name autocomplete.
    /// </summary>
    public interface IUserAndDepartmentAutoComplete : IBusinessBase
    {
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
        ICollection<SharingAutoCompleteData> GetUserAndDepartmentAutoCompleteList(string searchText, int userId, string dossierType);
        
        #endregion
    }
}
