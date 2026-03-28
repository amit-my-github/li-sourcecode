namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the site statistics.
    /// </summary>
    public interface ISiteStatistics : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the name of the site stat by.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns site statistics</returns>
        string GetSiteStatByName(string name);

        #endregion
    }
}