namespace LI.ServiceProxy
{
    /// <summary>
    /// Interface for the service proxy base.
    /// </summary>
    public interface IServiceProxyBase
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
