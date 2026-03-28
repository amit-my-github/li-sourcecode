using System;

namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Feature access setting data class
    /// </summary>
    public class FeatureAccessSettingData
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
        /// Gets or sets the feature code.
        /// </summary>
        /// <value>
        /// The feature code.
        /// </value>
        public string FeatureCode { get; set; }

        /// <summary>
        /// Gets or sets the feature name.
        /// </summary>
        /// <value>
        /// The feature name.
        /// </value>
        public string Feature { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the modified by.
        /// </summary>
        /// <value>
        /// The modified by.
        /// </value>
        public int? ModifiedBy { get; set; }

        /// <summary>
        /// Gets or sets the modified on.
        /// </summary>
        /// <value>
        /// The modified on.
        /// </value>
        public DateTime ModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether activate for all users.
        /// </summary>
        /// <value>
        /// <c>true</c> if activate for all users; otherwise, <c>false</c>.
        /// </value>
        public bool ActivateForAllUsers { get; set; }

        #endregion
    }
}