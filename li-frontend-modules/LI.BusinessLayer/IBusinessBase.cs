namespace LI.BusinessLayer
{
    /// <summary>
    /// Interface for the business base.
    /// </summary>
    public interface IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the UI culture code.
        /// </summary>
        /// <value>
        /// The UI culture code.
        /// </value>
        string UiCultureCode { get; set; }

        #endregion
    }
}
