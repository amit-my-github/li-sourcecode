using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Feature role access dto class
    /// </summary>
    /// <seealso cref="FeatureRoleAccess" />
    [Serializable]
    public class FeatureRoleAccessDTO : FeatureRoleAccess
    {
        /// <summary>
        /// Gets or sets the name of the role.
        /// </summary>
        /// <value>
        /// The name of the role.
        /// </value>
        public string RoleName { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }
    }
}
