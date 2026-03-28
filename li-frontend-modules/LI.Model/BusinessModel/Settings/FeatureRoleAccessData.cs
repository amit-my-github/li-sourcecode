namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Feature role access data class
    /// </summary>
    public class FeatureRoleAccessData : FeatureCompanyAccessData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the role code.
        /// </summary>
        /// <value>
        /// The role code.
        /// </value>
        public string Role { get; set; }

        #endregion
    }
}