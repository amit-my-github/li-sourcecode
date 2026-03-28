using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Move user view model class
    /// </summary>
    public class MoveUserViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveUserViewModel"/> class.
        /// </summary>
        public MoveUserViewModel()
        {
            UserDetailsViewModelList = new List<UserDetailsViewModel>();
            CompanyDataList = new List<CompanyData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user details view model list.
        /// </summary>
        /// <value>
        /// The user details view model list.
        /// </value>
        public ICollection<UserDetailsViewModel> UserDetailsViewModelList { get; private set; }

        /// <summary>
        /// Gets or sets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        public ICollection<CompanyData> CompanyDataList { get; private set; }

        /// <summary>
        /// Gets or sets the call from.
        /// </summary>
        /// <value>
        /// The call from.
        /// </value>
        public string CallFrom { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        #endregion
    }
}