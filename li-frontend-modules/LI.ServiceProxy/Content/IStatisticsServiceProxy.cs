namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Interface for the statistics service proxy.
    /// </summary>
    public interface IStatisticsServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the name of the script by Name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns script</returns>
        string GetScriptByName(string name);

        #endregion
    }
}
