using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save user access right request class
    /// </summary>
    public class SaveUserAccessRightRequest
    {
        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<UserAccessCode> AccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the access code ids.
        /// </summary>
        /// <value>
        /// The access code ids.
        /// </value>
        public ICollection<int> AccessCodeIds { get; set; }

        /// <summary>
        /// Gets or sets the publisher ids.
        /// </summary>
        /// <value>
        /// The publisher ids.
        /// </value>
        public ICollection<int> PublisherIds { get; set; }

        /// <summary>
        /// Gets or sets the company admin identifier.
        /// </summary>
        /// <value>
        /// The company admin identifier.
        /// </value>
        public int CompanyAdminId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the customer company.
        /// </summary>
        /// <value>
        /// The name of the customer company.
        /// </value>
        public string CustomerCompanyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the admin.
        /// </summary>
        /// <value>
        /// The name of the admin.
        /// </value>
        public string AdminName { get; set; }

        /// <summary>
        /// Gets or sets the name of the admin company.
        /// </summary>
        /// <value>
        /// The name of the admin company.
        /// </value>
        public string AdminCompanyName { get; set; }
    }
}