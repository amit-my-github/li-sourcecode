using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// All company user list response class.
    /// </summary>
    public class AllCompanyUserListResponse
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="AllCompanyUserListResponse"/> class.
        /// </summary>
        public AllCompanyUserListResponse()
        {
            Users = new List<AllCompanyUserData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user list.
        /// </summary>
        /// <value>
        /// The user list.
        /// </value>
        public ICollection<AllCompanyUserData> Users { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        #endregion
    }
}