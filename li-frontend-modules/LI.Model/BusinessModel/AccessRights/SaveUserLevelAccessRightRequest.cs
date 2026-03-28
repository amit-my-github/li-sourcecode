using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save user level access right request class
    /// </summary>
    public class SaveUserLevelAccessRightRequest
    {
        #region Constructor and Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="SaveUserLevelAccessRightRequest"/> class.
        /// </summary>
        public SaveUserLevelAccessRightRequest()
        {
            UserAccessCodes = new List<UserLevelAccessCode>();
        } 

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<UserLevelAccessCode> UserAccessCodes { get; private set; }

        /// <summary>
        /// Gets or sets the company admin identifier.
        /// </summary>
        /// <value>
        /// The company admin identifier.
        /// </value>
        public int AdminId { get; set; }

        /// <summary>
        /// Gets or sets the name of the admin.
        /// </summary>
        /// <value>
        /// The name of the admin.
        /// </value>
        public string AdminName { get; set; }

        /// <summary>
        /// Gets or sets the admin companyname.
        /// </summary>
        /// <value>
        /// The admin companyname.
        /// </value>
        public string AdminCompanyName { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the requested from.
        /// </summary>
        /// <value>
        /// The requested from.
        /// </value>
        public string RequestedFrom { get; set; }

        #endregion
    }
}
