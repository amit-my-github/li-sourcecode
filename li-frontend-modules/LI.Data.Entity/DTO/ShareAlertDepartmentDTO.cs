using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Share Alert Department DTO Class
    /// </summary>
    [Serializable]
    public class ShareAlertDepartmentDTO : ShareAlertDept
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public string SharingType { get; set; }
    }
}
