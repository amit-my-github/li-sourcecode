using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Feature access setting view model class
    /// </summary>
    public class FeatureAccessSettingViewModel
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
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminFeatureCode))]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the feature name.
        /// </summary>
        /// <value>
        /// The feature name.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminFeatureName))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminFeatureRemarks))]
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enabled; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminFeatureAccessIsEnabled))]
        public bool Enabled { get; set; }

        /// <summary>
        /// Gets or sets the activate for all users.
        /// </summary>
        /// <value>
        /// The activate for all users.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminFeatureActivateForAllUsers))]
        public bool ActivateForAllUsers { get; set; }

        #endregion
    }
}