using System;

namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Feature company access data class
    /// </summary>
    public class FeatureCompanyAccessData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the login user identifier.
        /// </summary>
        /// <value>
        /// The login user identifier.
        /// </value>
        public int LogOnUserId { get; set; }

        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public DateTime CreatedDate { get; set; }

        #endregion
    }
}